using System;
using UnityEngine;

[Serializable]
public class Wiederganger : Card
{
    public override void Initialize() {
        cardName = "Wiederganger";
        cardType = CardType.BattleEnd;
        targetType = TargetType.Piece;
        rank = Rank.Three;
        costMultiplier = 3.6f;
        tickType = TickType.Battle;
        doesTicks = false;
        turnDuration = -1;
        description = "Choose 1 piece. The first time its health drops below 1, set it to 1, end the battle, and consume this card.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override void OnWouldBeDestroyed(BattleContext ctx, Piece owner) {
        // Last Rites and anything else that calls Execute keeps its kill.
        // A healthy piece marked some other way is also left alone; this only answers a drop below 1.
        if (ctx.IsExecuted(owner) || owner.currentHealth >= 1f) return;
        owner.currentHealth = 1f;
        ctx.Spare(owner);
        ctx.EndBattle($"{owner.data.pieceName} revived with Wiederganger!");
        ctx.Announce("Wiederganger!", Color.yellow, owner);
        owner.RemoveImbuedCard(this);
    }
}
