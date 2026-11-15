using UnityEngine;
using System;

[Serializable]
public class TestRefresher1 : CardTestRoot {

    public override void Initialize() {
        cardType = CardType.Instant;
        rank = Rank.One;
        costMultiplier = 1.5f;
        effectAmount = .3f;
        targetType = TargetType.Piece;
        cardName = "Refresher1";
        description = $"<color={GameColors.GetStringColor(TextColor.Yellow)}>Choose 1 piece</color> and restore <color={GameColors.GetStringColor(TextColor.Green)}>30% of its max health</color>. Can cause current health to become larger than max health.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        targetPiece.currentHealth += Mathf.CeilToInt(targetPiece.data.initMaxHealth * effectAmount);
    }
}