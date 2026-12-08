using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ShopIconHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    public ShopIcon icon;
    public bool isHovered = false;
    Vector3 origScale = Vector3.one;
    private Coroutine hoverCoroutine;
    public float popupDelay = .25f;

    private void Awake() {
        icon = GetComponent<ShopIcon>();
        origScale = icon.transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        isHovered = true;
        Debug.Log("Mouse entered: " + gameObject.name);
        hoverCoroutine = StartCoroutine(ActivateAfterDelay());
        OnMouseEnterCustom();
    }

    public void OnPointerExit(PointerEventData eventData) {
        isHovered = false;
        hoverCoroutine = null;
        OnMouseExitCustom();
    }

    void StartHoverEffect() {
        if (icon != null) {
            icon.transform.localScale = origScale * 1.1f;
        }
    }

    void EndHoverEffect() {
        if (icon != null) {
            icon.transform.localScale = origScale;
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
            if (icon != null) {
                TooltipManager.Instance.ShowTooltip(BuildTooltipText(icon), Mouse.current.position.value);
                StartHoverEffect();
            }
        }
    }

    void OnMouseExitCustom() {
        if (TooltipManager.Instance != null) {
            TooltipManager.Instance.HideTooltip();
            EndHoverEffect();
        }
    }

    string BuildTooltipText(ShopIcon icon) {
        string s = icon.pData.pieceName;
        s += $"\n\n{icon.pData.shopDescription}";
        s = BuildStats(s);
        s = BuildCards(s);
        return s;
    }

    string BuildCards(string s) {
        if (icon.pData.initCards.Count == 0) {
            return s;
        }
        s += "\n\nInit Cards:";
        foreach (var card in icon.pData.initCards) {
            s += $"\n{card.cardName}";
        }
        return s;
    }

    string BuildStats(string s) {
        s += $"\n\nCost: {icon.pData.cost}\n";
        s += $"Move Range: {icon.pData.moveRange}\n";
        s += $"Max Health: {icon.pData.initMaxHealth}";
        return s;
    }
    
}
