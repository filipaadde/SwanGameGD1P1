using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TimingButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] RectTransform ring;
    [SerializeField] float startMultiplier = 3f; // ring starts this many times the button size
    [SerializeField] float hitWindow = 0.15f;    // seconds either side of perfect

    float approachTime;
    float elapsed;
    float startScale;
    float endScale;
    bool resolved;
    Action<bool> onResolved;

    void Awake()
    {
        RectTransform buttonRect = (RectTransform)transform;
        endScale = buttonRect.rect.width / ring.rect.width;
        startScale = endScale * startMultiplier;
    }

    public void Init(float approachTime, Action<bool> onResolved)
    {
        this.approachTime = approachTime;
        this.onResolved = onResolved;
    }

    void Update()
    {
        if (resolved) return;

        elapsed += Time.deltaTime;

        float t = elapsed / approachTime;
        float scale = Mathf.LerpUnclamped(startScale, endScale, t);
        ring.localScale = new Vector3(scale, scale, 1f);

        if (elapsed > approachTime + hitWindow)
            Resolve(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (resolved) return;

        bool hit = Mathf.Abs(elapsed - approachTime) <= hitWindow;
        Resolve(hit);
    }

    void Resolve(bool hit)
    {
        resolved = true;
        onResolved?.Invoke(hit);
        Destroy(gameObject);
    }
}