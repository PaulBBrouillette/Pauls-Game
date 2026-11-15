using System.Collections.Generic;
using UnityEngine;

public class GiveHealthToPiece : CardAction {
    public override void DoAction(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile, float effectAmount, int duration, bool existsUntilDestroyed, CardContext context) {
        targetPiece.currentHealth += Mathf.CeilToInt(targetPiece.data.initMaxHealth * effectAmount);
    }
}