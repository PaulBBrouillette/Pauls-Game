using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One battle, shared by every imbued card. Cards read it and request outcomes.
/// CombatManager is the only thing that rolls dice, plays animations, and destroys pieces.
///
/// Round order:
/// 1. OnBattleStart, once, before the first space press.
/// 2. ContributeDieModifiers, then OnBeforeRoll. Sneak attack is added after that unless a card suppressed it.
/// 3. Dice animate and health is subtracted.
/// 4. OnAfterRound.
/// 5. Health at 0 or below offers a save (OnWouldBeDestroyed) without setting Doom. Doom and Execute stay hard kills. Then confirmed deaths (OnDestructionConfirmed), then queued damage. New deaths repeat that once each.
/// </summary>
public class BattleContext {
    public Piece attacker;
    public Piece defender;
    public bool isSneakAttack;
    public int roundIndex;
    public bool endBattle;
    public bool suppressSneakAttackBonus;
    public string resultOverride;

    public bool attackerDoomed;
    public bool defenderDoomed;
    public bool attackerExecuted;
    public bool defenderExecuted;
    // Prevents bonus die from being cleared on the very first round if any exist
    public bool attackerBattleStartPrevention;
    public bool defenderBattleStartPrevention;

    readonly List<int> bonusDiceAttacker = new List<int>();
    readonly List<int> bonusDiceDefender = new List<int>();
    readonly List<CardEffectData> attackerDieEffects = new List<CardEffectData>();
    readonly List<CardEffectData> defenderDieEffects = new List<CardEffectData>();
    readonly List<BattleAnnouncement> announcements = new List<BattleAnnouncement>();

    float queuedDamageAttacker;
    float queuedDamageDefender;

    public BattleContext(Piece attacker, Piece defender, bool isSneakAttack) {
        this.attacker = attacker;
        this.defender = defender;
        this.isSneakAttack = isSneakAttack;
    }

    public Piece OpponentOf(Piece piece) {
        return piece == attacker ? defender : attacker;
    }

    public bool IsDoomed(Piece piece) {
        return piece == attacker ? attackerDoomed : defenderDoomed;
    }

    /// <summary>
    /// If a piece is doomed, then it cannot be spared by any card even Wiederganger.
    /// </summary>
    public void Doom(Piece piece) {
        if (piece == attacker) attackerDoomed = true;
        else defenderDoomed = true;
    }

    /// <summary>
    /// Save a piece from destruction if it is set to be destoryed a la Wiederganger, but will not spare then from the Doom status
    /// </summary>
    public void Spare(Piece piece) {
        if (IsExecuted(piece)) return;
        if (piece == attacker) attackerDoomed = false;
        else defenderDoomed = false;
    }

    /// <summary>
    /// Doom that a revive will not cancel. Use this when the card's whole point is to destroy the other piece.
    /// </summary>
    public void Execute(Piece piece) {
        Doom(piece);
        if (piece == attacker) attackerExecuted = true;
        else defenderExecuted = true;
    }

    public bool IsExecuted(Piece piece) {
        return piece == attacker ? attackerExecuted : defenderExecuted;
    }

    public void EndBattle(string result = null) {
        endBattle = true;
        if (!string.IsNullOrEmpty(result)) resultOverride = result;
    }

    public float HealthFraction(Piece piece) {
        int max = piece.data.initMaxHealth;
        if (max <= 0) return 0f;
        return piece.currentHealth / max;
    }

    public void AddBonusDie(Piece owner, int sides) {
        BonusDice(owner).Add(Mathf.Max(1, sides));
    }

    public List<int> BonusDice(Piece owner) {
        return owner == attacker ? bonusDiceAttacker : bonusDiceDefender;
    }

    public void AddDieEffect(Piece owner, CardEffectData effect) {
        DieEffects(owner).Add(effect);
    }

    public void RemoveDieEffects(Piece owner, string effectName) {
        DieEffects(owner).RemoveAll(effect => effect.cardName == effectName);
    }

    public List<CardEffectData> DieEffects(Piece owner) {
        return owner == attacker ? attackerDieEffects : defenderDieEffects;
    }

    public void QueueDamage(Piece target, float amount) {
        if (amount <= 0f || target == null) return;
        if (target == attacker) queuedDamageAttacker += amount;
        else queuedDamageDefender += amount;
    }

    public float ConsumeDamage(Piece target) {
        if (target == attacker) {
            float amount = queuedDamageAttacker;
            queuedDamageAttacker = 0f;
            return amount;
        }

        float defenderAmount = queuedDamageDefender;
        queuedDamageDefender = 0f;
        return defenderAmount;
    }

    public void Announce(string message, Color color, Piece anchor) {
        Debug.Log(message);
        announcements.Add(new BattleAnnouncement {
            message = message,
            color = color,
            anchor = anchor
        });
    }

    public void SetBattleStartPrevention(Piece owner) {
        if (owner == attacker) {
            attackerBattleStartPrevention = true;
        }
        else if (owner == defender) {
            defenderBattleStartPrevention = true;
        }
    }

    public List<BattleAnnouncement> TakeAnnouncements() {
        List<BattleAnnouncement> pending = new List<BattleAnnouncement>(announcements);
        announcements.Clear();
        return pending;
    }

    public string ListAnnouncements() {
        string s = "";
        s += string.Join(",", announcements);
        return s;
    }

    /// <summary>
    /// Drop per-roll scratch. Doom flags, queued damage, and announcements stay.
    /// </summary>
    public void BeginRound() {
        if (attackerBattleStartPrevention) {
            attackerBattleStartPrevention = false;
        }
        else {
            bonusDiceAttacker.Clear();
            attackerDieEffects.Clear();
        }
        
        if (defenderBattleStartPrevention) {
            defenderBattleStartPrevention = false;
        }
        else {
            bonusDiceDefender.Clear();
            defenderDieEffects.Clear();
        }
        suppressSneakAttackBonus = false;
        // May not have to do the clearing of bonus dice for every round if there is a card that gives bonus dice for every round... Will set another bool in the future to account for that
    }
}

public struct BattleAnnouncement {
    public string message;
    public Color color;
    public Piece anchor;
}
