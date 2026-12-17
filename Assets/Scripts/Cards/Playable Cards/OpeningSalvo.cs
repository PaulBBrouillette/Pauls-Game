using System;
using UnityEngine;

[Serializable]
public class OpeningSalvo : Card
{
    public int dieSides = 1;

    public override void Initialize() {
        cardName = "Opening Salvo";
        cardType = CardType.BattleStart;
        targetType = TargetType.Piece;
        rank = Rank.One;
        costMultiplier = 1.8f;
        effectAmount = 1f;
        dieSides = 6;
        doesTicks = true;
        tickType = TickType.Battle;
        turnDuration = 3;
        description = "Choose 1 piece. On the first exchange of each battle, it rolls 1 extra d6. Lasts 3 battles.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
        int avg = 0;
        foreach (int die in associatedPiece.data.dice) {
            avg += die;
        }
        dieSides = avg / associatedPiece.data.dice.Count;
    }

    public override void OnBattleStart(BattleContext ctx, Piece owner) {
        ctx.SetBattleStartPrevention(owner);
        int count = Mathf.Max(1, Mathf.RoundToInt(effectAmount));
        for (int i = 0; i < count; i++) {
            ctx.AddBonusDie(owner, dieSides);
        }
        ctx.Announce($"{cardName}: +{count}d{dieSides}", Color.green, owner);
    }
}
