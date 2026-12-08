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

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (swan.CurrentState == SwanController.State.Ready)
            yield return null;

        yield return new WaitForSeconds(0.5f); // short breather after launch

        while (swan.CurrentState == SwanController.State.Flying)
        {
            SpawnButton();
            yield return new WaitForSeconds(Random.Range(minGap, maxGap));
        }
    }

    void SpawnButton()
    {
        TimingButton b = Instantiate(buttonPrefab, canvasRect);

        Rect r = canvasRect.rect;
        Rect area = GetSpawnRect();
        float x = Random.Range(area.xMin, area.xMax);
        float y = Random.Range(area.yMin, area.yMax);

        RectTransform rt = (RectTransform)b.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);

        b.Init(Random.Range(minApproachTime, maxApproachTime), OnButtonResolved);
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