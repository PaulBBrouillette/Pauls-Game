using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlideStock : MonoBehaviour {
    [SerializeField] float duration = 0.3f;
    [SerializeField] bool startOpen = false;

    RectTransform rt;
    Vector2 openPos, closedPos;
    bool isOpen;
    Coroutine anim;

    void Awake() {
        rt = (RectTransform)transform;
        openPos = rt.anchoredPosition;
        closedPos = new Vector2(openPos.x + rt.rect.width + 20f, rt.anchoredPosition.y);
        isOpen = startOpen;
        rt.anchoredPosition = startOpen ? openPos : closedPos;
    }

    public void Toggle() {
        if (isOpen) {
            Close();
        }
        else {
            Open();
        }
    }

    // If true: open, if false: close
    public void Toggle(bool toggle) {
        if (toggle == true) {
            Open();
        }
        else {
            Close();
        }
    }

    public void Open() {
        isOpen = true;
        Slide(openPos);
    }

    public void Close() {
        isOpen = false;
        Slide(closedPos);
    }

    void Slide(Vector2 target) {
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animate(target));
    }

    IEnumerator Animate(Vector2 target) {
        Vector2 start = rt.anchoredPosition;
        float t = 0f;
        while (t < 1f) {
            t += Time.unscaledDeltaTime / duration;
            rt.anchoredPosition = Vector2.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        rt.anchoredPosition = target;
    }
}