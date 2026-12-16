using System;
using UnityEngine;

[Serializable]
public class CorneredAnimal : Card
{
    public override void Initialize() {
        cardName = "Cornered Animal";
        targetType = TargetType.Piece;
        effectAmount = 1.5f;
        rank = Rank.Two;
        tickType = TickType.Battle;
        doesTicks = true;
        cardType = CardType.BattleDiceEval;
        turnDuration = 3;
        description = "Select 1 piece and if it is sneak attacked, negate the attacker's bonus damage and lash back with 1.5x damage per die. Lasts 3 battles.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override void OnBeforeRoll(BattleContext ctx, Piece owner) {
        if (!ctx.isSneakAttack || owner != ctx.defender) return;

        ctx.suppressSneakAttackBonus = true;
        ctx.AddDieEffect(owner, new CardEffectData {
            cardName = cardName,
            multiplier = effectAmount,
            displayColor = Color.green
        });
        ctx.Announce($"{cardName}: sneak attack turned back", Color.yellow, owner);
    }
}
