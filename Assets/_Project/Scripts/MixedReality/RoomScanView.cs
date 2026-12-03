using Meta.XR.MRUtilityKit;
using TMPro;
using UnityEngine;

public class RoomScanView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private void Start()
    {
        label.text = "Кімната: завантаження";
        if (MRUK.Instance == null)
        {
            label.text = "Кімната: Scene API вимкнено";
            return;
        }
        MRUK.Instance.RegisterSceneLoadedCallback(ShowRoom);
    }

    private void ShowRoom()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            label.text = "Кімната: не знайдено";
            Debug.Log("Room scan: no room");
            return;
        }

        int floors = 0;
        int walls = 0;
        int tables = 0;
        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.FLOOR))
            {
                floors++;
            }
            else if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.WALL_FACE))
            {
                walls++;
            }
            else if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE))
            {
                tables++;
            }
        }

        label.text = $"Кімната: підлога {floors}, стіни {walls}, столи {tables}";
        Debug.Log($"Room scan: floor {floors}, walls {walls}, tables {tables}");
    }
}
