using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CombatManager : MonoBehaviour {
    public static CombatManager Instance;
    enum CombatPhase { Start, WaitForInput, RollingDice, NoInputAllowed, End, Inactive }

    [SerializeField] GameObject atkDiceLocation;
    [SerializeField] GameObject dfdDiceLocation;
    [SerializeField] TextMeshProUGUI atkHealthText;
    [SerializeField] TextMeshProUGUI dfdHealthText;
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] GameObject UIDie;
    [SerializeField] GameObject DiceLocation;
    public GameObject floatingText;
    public RectTransform canvasRect;

    CombatPhase phase;
    Piece attacker;
    Piece defender;
    bool isSneakAttack;
    BattleContext battle;

    void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        phase = CombatPhase.Inactive;
    }

    public void BeginCombat(Piece attacker, Piece defender, bool isSneakAttack) {
        this.attacker = attacker;
        this.defender = defender;
        this.isSneakAttack = isSneakAttack;
        battle = new BattleContext(attacker, defender, isSneakAttack);
        phase = CombatPhase.Start;
    }

    void Update() {
        switch (phase) {
            case CombatPhase.Start:
                phase = CombatPhase.NoInputAllowed;
                StartCoroutine(OpenBattle());
                break;

            case CombatPhase.WaitForInput:
                if (InputManager.Controls.Player.BattleAdvance.WasPressedThisFrame()) {
                    phase = CombatPhase.RollingDice;
                }
                break;

            case CombatPhase.RollingDice:
                phase = CombatPhase.NoInputAllowed;
                StartCoroutine(ResolveRound());
                break;

            case CombatPhase.End:
            case CombatPhase.NoInputAllowed:
            case CombatPhase.Inactive:
                break;
        }
    }

    IEnumerator OpenBattle() {
        ForEachCard(attacker, card => card.OnBattleStart(battle, attacker));
        ForEachCard(defender, card => card.OnBattleStart(battle, defender));
        yield return ShowAnnouncements();

        resultText.text = "Press Space to roll!";
        UpdateUI();
        phase = CombatPhase.WaitForInput;
    }

    IEnumerator ResolveRound() {
        battle.BeginRound();

        ForEachCard(attacker, card => card.ContributeDieModifiers(battle, attacker));
        ForEachCard(defender, card => card.ContributeDieModifiers(battle, defender));
        ForEachCard(attacker, card => card.OnBeforeRoll(battle, attacker));
        ForEachCard(defender, card => card.OnBeforeRoll(battle, defender));

        if (isSneakAttack && !battle.suppressSneakAttackBonus) {
            battle.AddDieEffect(attacker, new CardEffectData {
                cardName = "Sneak Attack",
                multiplier = 1.5f,
                displayColor = Color.green
            });
        }

        yield return ShowAnnouncements();

        int[] atkDice = attacker.RollTheDice(battle.BonusDice(attacker));
        int[] dfdDice = defender.RollTheDice(battle.BonusDice(defender));

        RectTransform dfdHealthTxt = dfdHealthText.GetComponent<RectTransform>();
        TargetShaker dfdShaker = dfdHealthText.GetComponent<TargetShaker>();
        RectTransform atkHealthTxt = atkHealthText.GetComponent<RectTransform>();
        TargetShaker atkShaker = atkHealthText.GetComponent<TargetShaker>();

        yield return PlayDice(attacker, defender, atkDice, battle.DieEffects(attacker), dfdHealthTxt, dfdShaker);
        yield return PlayDice(defender, attacker, dfdDice, battle.DieEffects(defender), atkHealthTxt, atkShaker);

        ForEachCard(attacker, card => card.OnAfterRound(battle, attacker));
        ForEachCard(defender, card => card.OnAfterRound(battle, defender));
        yield return ShowAnnouncements();
        UpdateUI();

        if (!RoundEndsBattle()) {
            battle.roundIndex++;
            resultText.text = "Press Space to roll!";
            phase = CombatPhase.WaitForInput;
            yield break;
        }

        ResolveFate();
        yield return ShowAnnouncements();
        FinishBattle();
    }

    IEnumerator PlayDice(Piece roller, Piece target, int[] rolls, List<CardEffectData> effects, RectTransform healthTxt, TargetShaker shaker) {
        foreach (int rolledValue in rolls) {
            GameObject die = Instantiate(UIDie, DiceLocation.transform.localScale, Quaternion.identity);
            die.transform.SetParent(DiceLocation.transform, false);
            DiceUI diceUi = die.GetComponent<DiceUI>();

            int original = Mathf.CeilToInt(rolledValue);
            int final = ApplyMultipliers(original, effects);
            Debug.Log($"{roller.data.pieceName} rolled {original}, dealt {final}");

            yield return StartCoroutine(diceUi.AnimateDice(
                original,
                final,
                healthTxt,
                effects,
                () => {
                    if (shaker != null) shaker.StartCoroutine(shaker.ShakeUI());
                }
            ));

            target.currentHealth -= final;
            UpdateUI();
        }
    }

    static int ApplyMultipliers(int rolled, List<CardEffectData> effects) {
        int final = rolled;
        if (effects == null) return final;
        foreach (CardEffectData effect in effects) {
            final = Mathf.CeilToInt(final * effect.multiplier);
        }
        return final;
    }

    bool RoundEndsBattle() {
        return battle.endBattle
            || battle.attackerDoomed
            || battle.defenderDoomed
            || attacker.currentHealth <= 0f
            || defender.currentHealth <= 0f;
    }

    void ResolveFate() {
        Debug.Log("ResolveFate: START");
        HashSet<Piece> offeredSave = new HashSet<Piece>();
        HashSet<Piece> confirmed = new HashSet<Piece>();
        // Low health is not Doom. Doom is a hard mark a save is not allowed to clear.
        // A piece at -5 still gets OnWouldBeDestroyed so Wiederganger can set it back to 1.
        for (int guard = 0; guard < 8; guard++) {
            bool acted = OfferSaves(offeredSave);
            acted |= ConfirmDeaths(confirmed);
            acted |= ApplyQueuedDamage();
            if (!acted) break;
        }
        Debug.Log(battle.ListAnnouncements());
        Debug.Log("ResolveFate: END");
    }

    /// <summary>
    /// Determines if a piece's health is below 1 OR they are doomed
    /// </summary>
    bool IsDying(Piece piece) {
        return piece.currentHealth <= 0f || battle.IsDoomed(piece);
    }

    /// <summary>
    /// If a piece is below 1 health, they can be saved by a WouldBeDestroyed card
    /// </summary>
    bool OfferSaves(HashSet<Piece> offeredSave) {
        bool acted = false;
        acted |= OfferSave(attacker, offeredSave);
        acted |= OfferSave(defender, offeredSave);
        return acted;
    }

    bool OfferSave(Piece piece, HashSet<Piece> offeredSave) {
        if (!IsDying(piece) || offeredSave.Contains(piece)) return false;
        offeredSave.Add(piece);
        ForEachCard(piece, card => card.OnWouldBeDestroyed(battle, piece));
        return true;
    }

    /// <summary>
    /// For pieces that are confirmed to be destroyed
    /// </summary>
    bool ConfirmDeaths(HashSet<Piece> confirmed) {
        bool acted = false;
        acted |= ConfirmDeath(attacker, confirmed);
        acted |= ConfirmDeath(defender, confirmed);
        return acted;
    }

    bool ConfirmDeath(Piece piece, HashSet<Piece> confirmed) {
        if (!IsDying(piece) || confirmed.Contains(piece)) return false;
        confirmed.Add(piece);
        ForEachCard(piece, card => card.OnDestructionConfirmed(battle, piece));
        return true;
    }

    bool ApplyQueuedDamage() {
        bool acted = false;
        float toAttacker = battle.ConsumeDamage(attacker);
        float toDefender = battle.ConsumeDamage(defender);

        if (toAttacker > 0f) {
            attacker.currentHealth -= toAttacker;
            acted = true;
        }

        if (toDefender > 0f) {
            defender.currentHealth -= toDefender;
            acted = true;
        }

        return acted;
    }

    void FinishBattle() {
        bool atkDead = IsDying(attacker);
        bool dfdDead = IsDying(defender);

        if (attacker != null) attacker.TickDownBattleImbuedCards();
        if (defender != null) defender.TickDownBattleImbuedCards();

        if (atkDead && attacker.currentHealth > 0f) attacker.currentHealth = 0f;
        if (dfdDead && defender.currentHealth > 0f) defender.currentHealth = 0f;
        UpdateUI();
        ShowResult(atkDead, dfdDead);

        if (atkDead) RemovePiece(attacker);
        if (dfdDead) RemovePiece(defender);

        GameplayManager.Instance.SetPhase(TurnPhase.BattleEnd);
        phase = CombatPhase.End;
    }

    void RemovePiece(Piece piece) {
        Debug.Log($"{piece.data.pieceName} was destroyed");
        GameplayManager.Instance.piecesOnBoard.Remove(piece);
        Destroy(piece.gameObject);
    }

    static void ForEachCard(Piece piece, Action<Card> action) {
        if (piece == null || piece.imbuedCards == null) return;
        Card[] cards = piece.imbuedCards.ToArray();
        for (int i = 0; i < cards.Length; i++) {
            Card card = cards[i];
            if (card == null || !piece.imbuedCards.Contains(card)) continue;
            action(card);
        }
    }

    IEnumerator ShowAnnouncements() {
        List<BattleAnnouncement> pending = battle.TakeAnnouncements();
        foreach (BattleAnnouncement note in pending) {
            TextMeshProUGUI healthLabel = note.anchor == defender ? dfdHealthText : atkHealthText;
            if (floatingText == null || canvasRect == null || healthLabel == null) continue;

            RectTransform anchor = healthLabel.rectTransform;

            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, anchor.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out Vector2 localPoint);

            GameObject textObj = Instantiate(floatingText, canvasRect);
            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchoredPosition = localPoint + new Vector2(0f, 40f);

            FloatingTextUI floating = textObj.GetComponent<FloatingTextUI>();
            if (floating == null) continue;
            yield return StartCoroutine(floating.Float(note.message, note.color));
        }
    }

    void UpdateUI() {
        if (atkHealthText != null && attacker != null) atkHealthText.text = attacker.currentHealth.ToString();
        if (dfdHealthText != null && defender != null) dfdHealthText.text = defender.currentHealth.ToString();
    }

    public void ResetUI() {
        atkHealthText.text = "";
        dfdHealthText.text = "";
        resultText.text = "";
    }

    void ShowResult(bool atkDead, bool dfdDead) {
        if (atkDead && dfdDead) resultText.text = "Both destroyed";
        else if (atkDead) resultText.text = "Attacker destroyed";
        else if (dfdDead) resultText.text = "Defender destroyed";
        else if (!string.IsNullOrEmpty(battle.resultOverride)) resultText.text = battle.resultOverride;
        else resultText.text = "Battle ended";
    }
}
