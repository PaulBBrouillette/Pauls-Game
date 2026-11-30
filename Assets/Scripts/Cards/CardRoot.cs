using System;
using System.Collections.Generic;
using UnityEngine;

//public enum CardContext { MainMap, Battle } // For right now cards can only be activated on the main map but CardContext tells where they will be activated, i.e. Bear One Another's Burdens will be CardContext MainMap and CardType OneTime which will activate immediately, but Wiederganger will be Imbue and BattleEnd and only be activated at the end of a battle 
public enum TargetType { Piece, Tile, TwoPiece, TwoTile, Player, YesNo } // After selecting a card, this will determine what targets you can choose from
public enum TickType { Normal, Battle } // Differentiates between when ticking down effects, Normal type tick down after every round, Battle tick down after they are used in battle
public enum CardType { 
    Instant, // Card is played instantly, like Bear One Another's Burdens
    MoveRangeMod, // On main map, this effects the target's stats such as movement range
    BattleDiceMod, // Effects dice rolls during battle
    BattleDiceEval, // Look closer at effects and possibly compare them with the other piece to determine what to do with dice
    BattleEnd, // Card effect is activated after a battle is concluded, like Wiederganger
} 

[Serializable]
public abstract class CardRoot {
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

    public virtual List<CardEffectData> DoDiceCalc(Piece piece1, Piece piece2, List<CardEffectData> piece1Effects, List<CardEffectData> piece2Effects, bool isSneakAttack) {
        return null;
    }

    public virtual void EvaluateAfterBattle(bool isPieceDestroyed) {

    }

    // In some cases like applying movement effects, the card can return data to the piece
    public virtual int DoMovementCalc() {
        return 0;
    }
}