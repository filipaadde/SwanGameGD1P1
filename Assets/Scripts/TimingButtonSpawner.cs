using System.Collections;
using UnityEngine;

public class TimingButtonSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] SwanController swan;
    [SerializeField] TimingButton buttonPrefab;
    [SerializeField] RectTransform canvasRect;

    [Header("Timing")]
    [SerializeField] float minApproachTime = 0.8f;
    [SerializeField] float maxApproachTime = 1.6f;
    [SerializeField] float minGap = 1.5f;
    [SerializeField] float maxGap = 2.5f;

    [Header("Flap")]
    [SerializeField] float flapStrength = 10f;

    [Header("Placement")]
    [SerializeField] Vector2 areaCenter = Vector2.zero;           // offset from the canvas center
    [SerializeField] Vector2 areaSize = new Vector2(1400f, 700f); // width and height of the spawn area

    [Header("Launch button")]
    [SerializeField] Vector2 launchButtonPosition = Vector2.zero; // offset from canvas center
    [SerializeField] float launchApproachTime = 1.5f;
    [SerializeField] float launchStartDelay = 1f;   // run time before the ring appears
    [SerializeField] float retryDelay = 0.5f;       // pause before a new ring after a miss

    bool launchResolved;
    bool launchHit;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        // Phase 1: launch ring, repeated until the player hits it
        yield return new WaitForSeconds(launchStartDelay);

        while (swan.CurrentState == SwanController.State.Running)
        {
            launchResolved = false;
            SpawnButton(launchButtonPosition, launchApproachTime, OnLaunchResolved);

            while (!launchResolved)
                yield return null;

            if (launchHit)
                swan.launch();
            else
                yield return new WaitForSeconds(retryDelay);
        }

        // Phase 2: flap buttons
        yield return new WaitForSeconds(0.5f);

        while (swan.CurrentState == SwanController.State.Flying)
        {
            SpawnRandomButton();
            yield return new WaitForSeconds(Random.Range(minGap, maxGap));
        }
    }

    void OnLaunchResolved(bool hit)
    {
        launchHit = hit;
        launchResolved = true;
    }

    void SpawnButton(Vector2 position, float approachTime, System.Action<bool> callback)
    {
        TimingButton b = Instantiate(buttonPrefab, canvasRect);

        RectTransform rt = (RectTransform)b.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;

        b.Init(approachTime, callback);
    }

    void SpawnRandomButton()
    {
        Rect area = GetSpawnRect();
        Vector2 pos = new Vector2(Random.Range(area.xMin, area.xMax),
                                  Random.Range(area.yMin, area.yMax));

        SpawnButton(pos, Random.Range(minApproachTime, maxApproachTime), OnButtonResolved);
    }

    void OnButtonResolved(bool hit)
    {
        if (hit)
            swan.Flap();
    }

    void OnDrawGizmos()
    {
        if (canvasRect == null) return;

        Rect area = GetSpawnRect();

        Vector3 center = canvasRect.TransformPoint(new Vector3(area.center.x, area.center.y, 0f));
        Vector3 size = canvasRect.TransformVector(new Vector3(area.width, area.height, 0f));
        size.z = 0.01f;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
    }

    Rect GetSpawnRect()
    {
        return new Rect(areaCenter - areaSize / 2f, areaSize);
    }
}