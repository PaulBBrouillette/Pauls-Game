using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CorneredAnimal : CardRoot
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
        description = "Select 1 piece and if it is sneak attacked, negate the attacker's bonus damage and lash back with 1.5 damage per dice. Lasts 3 battles.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override List<CardEffectData> DoDiceCalc(Piece piece1, Piece piece2, List<CardEffectData> piece1Effects, List<CardEffectData> piece2Effects, bool isSneakAttack) {
        // If this is attacker, and piece2 has this card, apply a debuff
        if (isSneakAttack) {
            piece1Effects.Add(new CardEffectData { cardName = this.cardName, multiplier = effectAmount, displayColor = Color.green });
        } 
        return piece1Effects;
    }
}