using System;
using System.Collections.Generic;

[Serializable]
public class HollowHand : CardRoot
{
    public override void Initialize() {
        cardName = "Hollow Hand";
        cardType = CardType.Instant;
        rank = Rank.Two;
        costMultiplier = 2.85f;
        targetType = TargetType.Player;
        effectAmount = .5f;
        doesTicks = false;
        description = "Target a player and delete a random half of their stocked cards and pieces.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        var rng = new Random();
        List<CardRoot> cards = targetOwner.cardsInStock;
        List<PieceData> pieces = targetOwner.piecesInStock;
        int cCount = cards.Count;
        int pCount = pieces.Count;

        if (pCount == 1) pieces.Clear();
        if (cCount == 1) cards.Clear();

        if (pCount > 1) {
            int removeCount = pCount / 2;
            for (int i = 0; i < removeCount; i++) {
                int randomIndex = rng.Next(pieces.Count);
                int lastIndex = pieces.Count - 1;
                pieces[randomIndex] = pieces[lastIndex];
                pieces.RemoveAt(lastIndex);
            }
        }
        if (cCount > 1) {
            int removeCount = cCount / 2;
            for (int i = 0; i < removeCount; i++) {
                int randomIndex = rng.Next(cards.Count);
                int lastIndex = cards.Count - 1;
                cards[randomIndex] = cards[lastIndex];
                cards.RemoveAt(lastIndex);
            }
        }
        targetOwner.cardsInStock = cards;
        targetOwner.piecesInStock = pieces;
    }
}