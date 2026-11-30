using System;

[Serializable]
public class Wiederganger : CardRoot
{
    public override void Initialize() {
        cardName = "Wiederganger";

    }

    public override void PlayCard(Player owner, Player targetOwner, Piece targetPiece, Piece secondPiece, Tile targetTile, Tile secondTile) {
        throw new System.NotImplementedException();
    }
}