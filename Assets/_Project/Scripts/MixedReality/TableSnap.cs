using Meta.XR.MRUtilityKit;
using UnityEngine;

public class TableSnap : MonoBehaviour
{
    [SerializeField] private Transform diorama;
    [SerializeField] private GameObject virtualTable;
    [SerializeField] private Vector2 footprint = new Vector2(0.8f, 1.6f);
    [SerializeField, Range(0.1f, 1f)] private float minScale = 0.5f;

    private void Start()
    {
        if (MRUK.Instance != null)
        {
            MRUK.Instance.RegisterSceneLoadedCallback(Snap);
        }
    }

    private void Snap()
    {
        MRUKAnchor table = FindTable(MRUK.Instance.GetCurrentRoom());
        if (table == null)
        {
            Debug.Log("Table snap: no table, diorama stays on virtual table");
            return;
        }

        Rect rect = table.PlaneRect.Value;
        Vector3 along = rect.height >= rect.width ? table.transform.up : table.transform.right;
        along = Vector3.ProjectOnPlane(along, Vector3.up).normalized;

        float width = Mathf.Min(rect.width, rect.height);
        float length = Mathf.Max(rect.width, rect.height);
        float scale = Mathf.Clamp(Mathf.Min(width / footprint.x, length / footprint.y), minScale, 1f);

        Vector3 center = table.transform.TransformPoint(rect.center);
        diorama.SetPositionAndRotation(center, Quaternion.LookRotation(along, Vector3.up));
        diorama.localScale = Vector3.one * scale;
        virtualTable.SetActive(false);
        Debug.Log($"Table snap: diorama placed on table {rect.width:F2} x {rect.height:F2} m, scale {scale:F2}");
    }

    private static MRUKAnchor FindTable(MRUKRoom room)
    {
        if (room == null)
        {
            return null;
        }

        MRUKAnchor best = null;
        float bestArea = 0f;
        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (!anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE) || !anchor.PlaneRect.HasValue)
            {
                continue;
            }

            Rect rect = anchor.PlaneRect.Value;
            float area = rect.width * rect.height;
            if (area > bestArea)
            {
                best = anchor;
                bestArea = area;
            }
        }
        return best;
    }
}
