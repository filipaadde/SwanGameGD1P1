using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TimingButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] RectTransform ring;
    [SerializeField] float startMultiplier = 3f; // ring starts this many times the button size
    [SerializeField] float earlyWindow = 0.15f;   // seconds before the perfect moment that still count
    [SerializeField] float lateWindow = 0.15f;    // seconds after the perfect moment that still count
    [SerializeField] float timingOffset = 0f;     // + shifts the judged moment later, - earlier
    [SerializeField] bool lockOnEarlyPress = true;
    [SerializeField] Color lockedColor = Color.red;

    [Header("Ring colors")]
    [SerializeField] Color idleColor = Color.black;
    [SerializeField] Color pressNowColor = Color.green;
    [SerializeField] float flashSpeed = 12f; // 0 = solid green, higher = faster blinking

    Image ringImage;

    float approachTime;
    float elapsed;
    float startScale;
    float endScale;
    bool resolved;
    Action<bool> onResolved;
    bool lockedOut;

    void Awake()
    {
        if (ring == null)
        {
            Debug.LogError("TimingButton: Ring slot is empty on " + name, this);
            return;
        }

        RectTransform buttonRect = (RectTransform)transform;
        endScale = buttonRect.rect.width / ring.rect.width;
        startScale = endScale * startMultiplier;

        ringImage = ring.GetComponent<Image>();

        if (ringImage == null)
        {
            Debug.LogError("TimingButton: the Ring object has no Image component", this);
            return;
        }

        ringImage.color = idleColor;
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
        float scale = Mathf.Lerp(startScale, endScale, t);
        ring.localScale = new Vector3(scale, scale, 1f);

        float perfectTime = approachTime + timingOffset;
        bool inWindow = elapsed >= perfectTime - earlyWindow && elapsed <= perfectTime + lateWindow;

        if (inWindow)
        {
            float blink = flashSpeed > 0f ? Mathf.PingPong(elapsed * flashSpeed, 1f) : 1f;
            ringImage.color = Color.Lerp(idleColor, pressNowColor, blink);
        }
        else
        {
            ringImage.color = idleColor;
        }

        if (elapsed > approachTime + timingOffset + lateWindow)
            Resolve(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (resolved || lockedOut) return;

        // negative = early, positive = late
        float error = elapsed - (approachTime + timingOffset);

        if (error < -earlyWindow)
        {
            if (lockOnEarlyPress)
                lockedOut = true;   // can't press again, will time out as a miss
            else
                Resolve(false);
            return;
        }

        Resolve(error <= lateWindow);
    }

    void Resolve(bool hit)
    {
        resolved = true;
        onResolved?.Invoke(hit);
        Destroy(gameObject);
    }
}