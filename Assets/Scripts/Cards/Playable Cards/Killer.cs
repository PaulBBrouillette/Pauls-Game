using System;
using UnityEngine;

[Serializable]
public class Killer : Card
{
    public override void Initialize() {
        cardName = "Killer";
        cardType = CardType.BattleEnd;
        targetType = TargetType.Piece;
        rank = Rank.Two;
        costMultiplier = 2.4f;
        effectAmount = 5f;
        doesTicks = true;
        tickType = TickType.Battle;
        turnDuration = 3;
        description = "Choose 1 piece. If it is destroyed, it first deals 5 damage to the other piece. Lasts 3 battles.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override void OnDestructionConfirmed(BattleContext ctx, Piece owner) {
        int damage = Mathf.Max(1, Mathf.RoundToInt(effectAmount));
        ctx.QueueDamage(ctx.OpponentOf(owner), damage);
        ctx.Announce($"{cardName}: {damage} parting damage", Color.red, ctx.OpponentOf(owner));
    }
}
