using System;
using UnityEngine;

//public enum CardContext { MainMap, Battle } // For right now cards can only be activated on the main map but CardContext tells where they will be activated, i.e. Bear One Another's Burdens will be CardContext MainMap and CardType OneTime which will activate immediately, but Wiederganger will be Imbue and BattleEnd and only be activated at the end of a battle 
public enum TargetType { Piece, Tile, TwoPiece, TwoTile, Player, YesNo } // After selecting a card, this will determine what targets you can choose from
public enum TickType { Normal, Battle } // Differentiates between when ticking down effects, Normal type tick down after every round, Battle tick down after they are used in battle
public enum CardType { 
    Instant, // Card is played instantly, like Bear One Another's Burdens
    MoveRangeMod, // On main map, this effects the target's stats such as movement range
    BattleDiceMod, // Multiplies each die by effectAmount. The base CardRoot hook already reports that.
    BattleDiceEval, // Before each roll. Compare the two pieces, change dice, cancel sneak attack, and so on.
    BattleEnd, // A piece would be destroyed, or that destruction was not cancelled.
    BattleStart, // Once, when the battle opens.
    BattleAfterRound, // After both sides have dealt their damage for this exchange.
} 

[Serializable]
public abstract class Card {
    public string cardName;
    //public CardContext context;
    public TargetType targetType;
    public CardType cardType;
    public TickType tickType;
    //[SerializeReference]
    //public List<StatusEffect> effects = new List<StatusEffect>();
    public int turnDuration = -1; // If imbued, how many turns the effect will last. If it will last forever, then it is -1
    public bool doesTicks = true; // If false, then this card will not tick down and last forever until the piece or team is destroyed. Essentially has an infinite turn duration
    public string id; // Unique identifier for this card for purposes of referencing it
    public Sprite shopIcon;
    public int cost; // DO NOT SET: Set costMultiplier instead
    public float costMultiplier; // 1.0-2.0 Rank One, 2.1-3.2 Rank Two, 3.3-4.0 Rank Three
    public float effectAmount; // Amount if this card adds things, such as extra turns
    public Rank rank;
    public string description;
    public Piece associatedPiece;
    public Tile associatedTile;
    public Player associatedPlayer;
    public Team associatedTeam;
    public string code; // Card unique string to quickly check for a specific card from a list of cards
   
    /// <summary>
    /// Declare any unique variables on card setup
    /// </summary>
    public abstract void Initialize();

    public abstract void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile);

    public void TickDownNormal() {
        if (doesTicks && tickType == TickType.Normal) {
            turnDuration--;
        }
    }

    public void TickDownBattle() {
        if (doesTicks && tickType == TickType.Battle) {
            turnDuration--;
        }
    }

    // In some cases like applying movement effects, the card can return data to the piece
    public virtual int DoMovementCalc() {
        return 0;
    }

    // Battle hooks. Override the moment this card cares about. cardType does not choose the hook;
    // CombatManager offers every hook to every imbued card, and the default does nothing.
    // Ask BattleContext for extra dice, die multipliers, healing, doom, a spare, or queued damage.
    // Do not destroy pieces or roll dice from a card.

    public virtual void OnBattleStart(BattleContext ctx, Piece owner) {
    }

    public virtual void ContributeDieModifiers(BattleContext ctx, Piece owner) {
        if (cardType != CardType.BattleDiceMod || effectAmount == 0f) return;
        ctx.AddDieEffect(owner, new CardEffectData {
            cardName = cardName,
            multiplier = effectAmount,
            displayColor = Color.green
        });
    }

    public virtual void OnBeforeRoll(BattleContext ctx, Piece owner) {
    }

    public virtual void OnAfterRound(BattleContext ctx, Piece owner) {
    }

    // Health is below 1, or another card marked this piece. Set health and Spare to cancel it.
    public virtual void OnWouldBeDestroyed(BattleContext ctx, Piece owner) {
    }

    // The spare pass did not cancel this death. Queue a parting shot here like Clapback or do something else, 
    // but this piece is going down and nothing can stop it
    public virtual void OnDestructionConfirmed(BattleContext ctx, Piece owner) {
    }
}