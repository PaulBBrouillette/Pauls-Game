using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour {
    public int initPieceMoves = 10; // At the beginning of a turn, set the amount of pieces moves to this amount
    public int remainingPieceMoves;
    public int money;
    public Team team;
    public PlayerType type;
    [SerializeReference, SubclassSelector]
    public List<CardRoot> cardsInStock; // Purchased cards from the store
    public List<PieceData> piecesInStock; // Purchased pieces from the store
    public List<CardRoot> imbuedCards; // Effects currently imbued on this player
    public int ownedTiles;

    public void setTeam(Team team) {
        this.team = team;
    }

    public Team getTeam() {
        return this.team;
    }

    public void setMoney(int money) {
        this.money = money;
    }

    public void AddMoney(int money) {
        this.money += money;
    }

    public void setPlayerType(PlayerType type) {
        this.type = type;
    }

    public PlayerType getPlayerType() {
        return this.type;
    }

    public void ResetMoves() {
        this.remainingPieceMoves = initPieceMoves;
        /*
        StatusHost host = GetComponent<StatusHost>();
        foreach (StatusEffect effect in host.getEffects()) {
            Debug.Log("Effect: " + effect.effectName);
            // Extra turns
            if (effect.id == CardId.N_HPTHDL) {
                this.remainingPieceMoves = (int)effect.power;
            }
        }
        */
    }

    public void AddPieceToStock(PieceData piece) {
        piecesInStock.Add(piece);
    }

    public void RemovePieceFromStock(PieceData piece) {
        piecesInStock.Remove(piece);
    }

    public void AddCardToStock(CardRoot card) {
        cardsInStock.Add(card);
    }

    public void RemoveCardFromStock(CardRoot card) { 
        cardsInStock.Remove(card);
    }

    public int GetTotalMoveRange() {
        int totalMoves = remainingPieceMoves;
        /*
        StatusHost host = GetComponent<StatusHost>();
        foreach (StatusEffect effect in host.getEffects()) {
            // Homeopathic Delusion
            if (effect.id == CardId.N_HPTHDL) {
                return (int)effect.power;
            }
        }
        */
        return totalMoves;
    }
}