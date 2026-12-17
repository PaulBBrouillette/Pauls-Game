using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Piece : MonoBehaviour {
    public Team team;
    public PieceData data;
    public TileSide currentSide;
    public bool isOnSideA; // corresponds to occupantA vs occupantB
    public float currentHealth;
    public int movesRemaining; // The amount of moves remaining for this piece for this turn
    public Tile currentTile;
    [SerializeReference, SubclassSelector]
    public List<Card> imbuedCards = new List<Card>();

    public void Initialize(PieceData data, Team team) {
        this.data = data;
        movesRemaining = data.moveRange;
        setTeam(team);
    }

    public void TickDownNormalImbuedCards() {
        for (int i = imbuedCards.Count - 1; i >= 0; i--) {
            Card card = imbuedCards[i];
            // Only tick down imbued card if it ticks, duh...
            if (card.doesTicks) {
                if (TickType.Normal == card.tickType) {
                    card.TickDownNormal();
                    if (card.turnDuration <= 0) {
                        RemoveImbuedCard(card);
                    }
                }
            }
        }
    }

    public void TickDownBattleImbuedCards() {
        for (int i = imbuedCards.Count - 1; i >= 0; i--) {
            Card card = imbuedCards[i];
            if (card.doesTicks) {
                if (TickType.Battle == card.tickType) {
                    card.TickDownBattle();
                    if (card.turnDuration <= 0) {
                        RemoveImbuedCard(card);
                    }
                }
            }
        }
    }

    public Team getTeam() {
        return team;
    }

    public void setTeam(Team team) {
        this.team = team;
    }

    public void SetPosition(TileSide side, bool isA) {
        currentSide = side;
        isOnSideA = isA;
    }

    public void ResetMoves() {
        movesRemaining = data.moveRange;
    }

    public void AddImbuedCard(Card card) {
        imbuedCards.Add(card);
    }

    public void RemoveImbuedCard(Card card) {
        Debug.Log("REMOVED CARD " + card.cardName);
        imbuedCards.Remove(card);
    }

    // Get move range, plus any extra range from effects
    public int getTotalMoveRange() {
        int totalMoves = movesRemaining;

        foreach (Card card in imbuedCards) {
            if (card.cardType == CardType.MoveRangeMod) {
                totalMoves = (int)card.DoMovementCalc();
            }
        }
        return totalMoves;
    }

    public int[] RollTheDice(IList<int> extraSides = null) {
        int extraCount = extraSides == null ? 0 : extraSides.Count;
        int[] total = new int[data.dice.Count + extraCount];
        Debug.Log($"{data.pieceName} rolls {data.dice.Count} dice + {extraCount} extra");

        for (int i = 0; i < data.dice.Count; i++) {
            total[i] = UnityEngine.Random.Range(1, data.dice[i] + 1);
        }

        for (int i = 0; i < extraCount; i++) {
            int sides = Mathf.Max(1, extraSides[i]);
            total[data.dice.Count + i] = UnityEngine.Random.Range(1, sides + 1);
        }

        return total;
    }
}