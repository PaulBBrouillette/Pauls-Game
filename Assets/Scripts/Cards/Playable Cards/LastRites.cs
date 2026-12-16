using System;
using UnityEngine;

[Serializable]
public class LastRites : Card
{
    public float healthThreshold = 0.10f;

    public override void Initialize() {
        cardName = "Last Rites";
        cardType = CardType.BattleAfterRound;
        targetType = TargetType.Piece;
        rank = Rank.Three;
        costMultiplier = 3.4f;
        effectAmount = 0.5f;
        healthThreshold = 0.10f;
        doesTicks = true;
        tickType = TickType.Battle;
        turnDuration = 3;
        description = "Choose 1 piece. After an exchange, if it is still alive and at 10% health or less, heal it to 50% and destroy the other piece. Consumed when it triggers. Otherwise lasts 3 battles.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override void OnAfterRound(BattleContext ctx, Piece owner) {
        float fraction = ctx.HealthFraction(owner);
        if (fraction <= 0f || fraction > healthThreshold) return;

        float healTo = owner.data.initMaxHealth * effectAmount;
        if (owner.currentHealth < healTo) owner.currentHealth = healTo;

        ctx.Execute(ctx.OpponentOf(owner));
        ctx.EndBattle($"{cardName}");
        ctx.Announce($"{cardName}: healed, opponent executed", Color.yellow, owner);
        owner.RemoveImbuedCard(this);
    }
}
