using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class StockHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    PieceDisplay pieceDisplay;
    CardDisplay cardDisplay;
    public bool isHovered = false;
    Color origColor = Color.white;
    Vector3 origScale = Vector3.one;
    private Coroutine hoverCoroutine;
    public float popupDelay = .25f;
    public string displayType;

    private void Awake() {
        try {
            cardDisplay = GetComponent<CardDisplay>();
            displayType = "Card";
            origColor = cardDisplay.GetComponent<Color>();
            origScale = cardDisplay.transform.localScale;
        }
        catch {
        }

        try {
            pieceDisplay = GetComponent<PieceDisplay>();
            displayType = "Piece";
            origColor = pieceDisplay.GetComponent<Color>();
            origScale = pieceDisplay.transform.localScale;
        }
        catch {
        }
    }

    void Update() {
        if (isHovered) {
            if (cardDisplay != null) {
                if (InputManager.Controls.Player.Select.triggered) {
                    Debug.Log("Pressed " + cardDisplay.data.cardName);
                    GameplayManager.Instance.ChooseCardToPlace(cardDisplay.data, cardDisplay.id);
                }
            }
            else if (pieceDisplay != null) {
                if (InputManager.Controls.Player.Select.triggered) {
                    Debug.Log("Pressed " + pieceDisplay.data.pieceName);
                    GameplayManager.Instance.ChoosePieceToPlace(pieceDisplay.data, pieceDisplay.id);
                }
            }
        }
    }

    IEnumerator ActivateAfterDelay() {
        yield return new WaitForSeconds(popupDelay);
        if (!isHovered) {
            hoverCoroutine = null;
            yield break;
        }
        hoverCoroutine = null;
    }

    void OnMouseEnterCustom() {
        if (TooltipManager.Instance != null) {
            if (cardDisplay != null) {
               TooltipManager.Instance.ShowTooltip(BuildTooltipText(cardDisplay), Mouse.current.position.value);
            }
            else if (pieceDisplay != null) {
                TooltipManager.Instance.ShowTooltip(BuildTooltipText(pieceDisplay), Mouse.current.position.value);
            }
        }
    }

    void OnMouseExitCustom() {
        if (TooltipManager.Instance != null) {
            TooltipManager.Instance.HideTooltip();
        }
    }

    string BuildTooltipText(PieceDisplay piece) {
        string s = "";
        s += piece.data.name + "\n\n";
        s += "Health: " + piece.data.initMaxHealth;
        s = BuildEffectList(piece.data, s);
        return s;
    }

    string BuildEffectList(PieceData piece, string str) {
        List<Card> imbuedCards = piece.initCards;
        if (imbuedCards == null || imbuedCards.Count == 0) {
            return str;
        }
        else {
            str += "\n\nEffects:";
            foreach (Card card in imbuedCards) {
                str += "\n" + card.cardName;
            }
            return str;
        }
    }

    string BuildTooltipText(CardDisplay card) {
        string s = "";
        s += card.data.description;
        return s;
    }

    void StartHoverEffect() {
        if (cardDisplay != null) {
            cardDisplay.transform.localScale = origScale * 1.2f;
        }
        else if (pieceDisplay != null) {
            pieceDisplay.transform.localScale = origScale * 1.2f;
        }
    }

    void EndHoverEffect() {
        if (cardDisplay != null) {
            cardDisplay.transform.localScale = origScale;
        }
        else if (pieceDisplay != null) {
            pieceDisplay.transform.localScale = origScale;
        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        isHovered = true;
        Debug.Log("Mouse entered: " + gameObject.name);
        hoverCoroutine = StartCoroutine(ActivateAfterDelay());
        OnMouseEnterCustom();
        StartHoverEffect();
    }

    public void OnPointerExit(PointerEventData eventData) {
        isHovered = false;
        hoverCoroutine = null;
        OnMouseExitCustom();
        EndHoverEffect();
    }
}
