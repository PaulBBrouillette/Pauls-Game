using System.Collections;
using UnityEngine;

public class ShopIcon : MonoBehaviour {
    private float initMaxAngle = 15f;
    private float initSwingDuration = .5f;
    [SerializeField] private float maxAngle = 15f;
    [SerializeField] private float swingDuration = .5f;
    [SerializeField] private float minWaitInterval = 1.5f;
    [SerializeField] private float maxWaitInterval = 2.5f;
    [SerializeField] private AnimationCurve swingaling;
    private Coroutine swingCoroutine;
    public PieceData pData;

    private void OnEnable() {
        swingCoroutine = StartCoroutine(SwingLoop());
    }

    private void OnDisable() {
        if (swingCoroutine != null) {
            StopCoroutine(swingCoroutine);
            swingCoroutine = null;
        }
        transform.localRotation = Quaternion.identity;
    }

    private IEnumerator SwingLoop() {
        bool swingRight = Random.value > 0.5f;
        float initialZ = swingRight ? maxAngle : -maxAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, initialZ);

        while (true) {
            swingDuration = Random.Range(initSwingDuration, initSwingDuration + 1f);
            maxAngle = Random.Range(initMaxAngle - 7, initMaxAngle + 25);
            float randomInterval = Random.Range(minWaitInterval, maxWaitInterval);
            float pauseTime = Mathf.Max(0f, randomInterval - swingDuration);
            float waitTimer = 0f;
            while (waitTimer < pauseTime) {
                waitTimer += Time.deltaTime;
                yield return null;
            }

            Quaternion startRot = transform.localRotation;
            float targetZ = swingRight ? -maxAngle : maxAngle;
            Quaternion endRot = Quaternion.Euler(0f, 0f, targetZ);

            float elapsed = 0f;
            while (elapsed < swingDuration) {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / swingDuration);
                float curveValue = swingaling.Evaluate(t);

                transform.localRotation = Quaternion.LerpUnclamped(startRot, endRot, curveValue);
                yield return null;
            }

            transform.localRotation = endRot;
            swingRight = !swingRight;
        }
    }
}