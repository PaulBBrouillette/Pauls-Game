using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ShopIconHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    public ShopIcon icon;
    public bool isHovered = false;
    Vector3 origScale = Vector3.one;
    private Coroutine hoverCoroutine;
    bool endCoroutine = false;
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

    void Update() {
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
        endCoroutine = false;
    }

    string BuildTooltipText(ShopIcon icon) {
        return "You are a fruit";
    }
}
