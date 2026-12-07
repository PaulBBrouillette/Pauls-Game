using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class PieceHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    private Piece piece;
    public bool isHovered = false;
    Color origColor = Color.white;
    Vector3 origScale = Vector3.one;
    private Coroutine hoverCoroutine;
    bool endCoroutine = false;
    public float popupDelay = .25f;

    void Awake() {
        piece = GetComponent<Piece>();
        origColor = piece.GetComponent<SpriteRenderer>().material.color;
        origScale = piece.transform.localScale;
    }

    void Update() {
        //if (TooltipManager.Instance.panelObject.activeSelf) return; // To prevent more than one showing up

        //Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        //RaycastHit2D hit = Physics2D.GetRayIntersection(ray);
        //bool hitThisPiece = (hit.collider != null && hit.collider.gameObject == gameObject);

        //if (endCoroutine) {
        //    endCoroutine = false;
        //    OnMouseEnterCustom();
        //}

        //if (hitThisPiece && !isHovered) {
        //    isHovered = true;
        //    ChangeColorStart();
        //    hoverCoroutine = StartCoroutine(ActivateAfterDelay());
        //}
        //else if (!hitThisPiece && isHovered) {
        //    ChangeColorEnd();
        //    if (hoverCoroutine != null) {
        //        StopCoroutine(hoverCoroutine);
        //        hoverCoroutine = null;
        //    }
        //    isHovered = false;
        //    OnMouseExitCustom();
        //}

    }
    IEnumerator ActivateAfterDelay() {
        yield return new WaitForSeconds(popupDelay);
        endCoroutine = true;
        if (!isHovered) {
            hoverCoroutine = null;
            yield break;
        }
        hoverCoroutine = null;
    }

    void OnMouseEnterCustom() {
        Debug.Log($"Hovered over: {name}");
        if (TooltipManager.Instance != null) {
            TooltipManager.Instance.ShowTooltip(BuildPieceContent(piece), Mouse.current.position.value);
        }
    }

    void OnMouseExitCustom() {
        Debug.Log($"Left: {name}");
        if (TooltipManager.Instance != null) {
            TooltipManager.Instance.HideTooltip();
        }
        endCoroutine = false;
    }

    void ChangeColorStart() {
        piece.GetComponent<SpriteRenderer>().material.color = Color.red;
        piece.transform.localScale = new Vector3(origScale.x * 1.5f, origScale.y * 1.5f, 1.0f);
    }

    void ChangeColorEnd() {
        piece.GetComponent<SpriteRenderer>().material.color = origColor;
        piece.transform.localScale = origScale;
    }

    string BuildPieceContent(Piece piece) {
        string s = "";
        s += piece.data.pieceName + "\n\n";
        s += "Health: " + piece.currentHealth + "/" + piece.data.initMaxHealth;
        s = BuildMoveRange(piece, s);
        s = BuildDiceRange(piece, s);
        s = BuildEffectList(piece, s);
        return s;
    }

    string BuildEffectList(Piece piece, string str) {
        List<CardRoot> imbuedCards = piece.imbuedCards;
        if (imbuedCards == null || imbuedCards.Count == 0) {
            return str;
        }
        else {
            str += "\n\nEffects:";
            foreach (CardRoot card in imbuedCards) {
                str += "\n" + card.cardName;
                if (card.doesTicks) str += $"({card.turnDuration})";
            }
            return str;
        }
    }

    string BuildMoveRange(Piece piece, string str) {
        return str += $"\nMove range: {piece.getTotalMoveRange()}";
    }

    string BuildDiceRange(Piece piece, string str) {
        int low = 0;
        int high = 0;
        foreach (int i in piece.data.dice) {
            low++;
            high += i;
        }
        return str + $"\n\nDamage per die:{low}-{high}";
    }

    public void OnPointerEnter(PointerEventData eventData) {
        if (TooltipManager.Instance != null) {
            isHovered = true;
            if (piece != null) {
                ChangeColorStart();
                TooltipManager.Instance.ShowTooltip(BuildPieceContent(piece), Mouse.current.position.value);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData) {
        isHovered = false;
        if (TooltipManager.Instance != null) {
            ChangeColorEnd();
            TooltipManager.Instance.HideTooltip();
        }
        endCoroutine = false;
    }

    public void StopHover() {
        isHovered = false;
        if (TooltipManager.Instance != null) {
            ChangeColorEnd();
            TooltipManager.Instance.HideTooltip();
        }
    }
}