using UnityEngine;
using System;

[Serializable]
public class TestRefresher2 : CardTestRoot
{
    public override void Initialize() {
        cardType = CardType.Instant;
        rank = Rank.Two;
        costMultiplier = 2.1f;
        effectAmount = .55f;
        targetType = TargetType.TwoPiece;
        cardName = "Refresher2";
        description = $"<color={GameColors.GetStringColor(TextColor.Yellow)}>Choose 2 pieces</color> and restore <color={GameColors.GetStringColor(TextColor.Green)}>55% of their max health</color>. Can cause current health to become larger than max health.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        targetPiece.currentHealth += Mathf.CeilToInt(targetPiece.data.initMaxHealth * effectAmount);
        secondPiece.currentHealth += Mathf.CeilToInt(targetPiece.data.initMaxHealth * effectAmount);
    }
}