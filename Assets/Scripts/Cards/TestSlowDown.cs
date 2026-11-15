using System;

[Serializable]
public class TestSlowDown : CardTestRoot
{
    public override void Initialize() {
        cardType = CardType.MoveRangeMod;
        rank = Rank.One;
        costMultiplier = .5f;
        effectAmount = .55f;
        targetType = TargetType.Piece;
        doesTicks = true;
        turnDuration = 3;
        tickType = TickType.Normal;
        cardName = "Slow Down";
        description = $"<color={GameColors.GetStringColor(TextColor.Yellow)}>Choose 1 piece</color> and reduce its <color={GameColors.GetStringColor(TextColor.Red)}>move range to 1</color> for <color={GameColors.GetStringColor(TextColor.Yellow)}>3 turns</color>.";
    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        associatedPiece = targetPiece;
        associatedPiece.AddImbuedCard(this);
    }

    public override int DoMovementCalc() {
        // If this piece's move range is different than the moves remaning (i.e. it has moved), then return 0. Else, they get 1 move
        if (associatedPiece.data.moveRange != associatedPiece.movesRemaining) {
            return 0;
        }
        else {
            return 1;
        }
    }
}