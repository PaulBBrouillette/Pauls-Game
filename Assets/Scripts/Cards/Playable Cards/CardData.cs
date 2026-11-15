using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/New Card")]
[Serializable]
public class CardData : ScriptableObject {
    public string cardName;
    public CardContext context;
    public TargetType targetType;
    public CardType cardType;
    [SerializeReference]
    public List<CardAction> actions = new List<CardAction>();
    public int turnDuration = -1; // If imbued, how many turns the effect will last. If it will last forever, then it is -1
    public bool existsUntilDestroyed; // If true, then this will exist forever until it is used or the piece is destroyed
    public string id; // Unique identifier for this card for purposes of referencing it
    public Sprite shopIcon;
    public int cost;
    public float costMultiplier; // 1.0-2.0 Rank One, 2.1-3.2 Rank Two, 3.3-4.0 Rank Three
    public float effectAmount; // Amount if this card adds things, such as extra turns
    public Rank rank;
    public string description;

    public void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        foreach (CardAction action in actions) {
            action.Activate(owner, targetOwner, targetPiece, secondPiece, targetTile, secondTile, turnDuration, existsUntilDestroyed, effectAmount, context);
            Debug.Log("CardData: Calling Activate on card");
        }
    }
}