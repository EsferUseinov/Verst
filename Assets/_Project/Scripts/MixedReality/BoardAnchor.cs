using System;
using System.Collections.Generic;
using Oculus.Interaction;
using TMPro;
using UnityEngine;

public class BoardAnchor : MonoBehaviour
{
    private const string UuidKey = "BoardAnchorUuid";

    [SerializeField] private Grabbable grabbable;
    [SerializeField] private TMP_Text label;

    private readonly List<OVRSpatialAnchor.UnboundAnchor> unbound = new List<OVRSpatialAnchor.UnboundAnchor>();
    private OVRSpatialAnchor anchor;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private bool releasePending;
    private bool busy;

    private void Awake()
    {
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        grabbable.WhenPointerEventRaised += OnPointerEvent;
    }

    private void OnDisable()
    {
        grabbable.WhenPointerEventRaised -= OnPointerEvent;
    }

    private void Start()
    {
        if (Guid.TryParse(PlayerPrefs.GetString(UuidKey, ""), out Guid uuid))
        {
            Load(uuid);
        }
        else
        {
            label.text = "Якір табла: немає";
        }
    }

    private void LateUpdate()
    {
        if (releasePending && grabbable.SelectingPointsCount == 0)
        {
            releasePending = false;
            Level();
            Save();
        }

        if (anchor != null && anchor.Localized && grabbable.SelectingPointsCount == 0)
        {
            transform.SetPositionAndRotation(anchor.transform.position, anchor.transform.rotation);
        }
    }

    public void ResetAnchor()
    {
        if (busy)
        {
            return;
        }
        Erase();
        transform.localPosition = homePosition;
        transform.localRotation = homeRotation;
        label.text = "Якір табла: скинуто";
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            releasePending = false;
        }
        else if (evt.Type == PointerEventType.Unselect)
        {
            releasePending = true;
        }
    }

    private void Level()
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        if (forward.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }
    }

    private async void Save()
    {
        if (busy)
        {
            return;
        }
        busy = true;
        Erase();
        label.text = "Якір табла: збереження";

        anchor = CreateAnchorObject(transform.position, transform.rotation);
        if (!await anchor.WhenLocalizedAsync())
        {
            Fail("Anchor create failed");
            return;
        }

        var result = await anchor.SaveAnchorAsync();
        if (!result.Success)
        {
            Fail($"Anchor save failed: {result.Status}");
            return;
        }

        PlayerPrefs.SetString(UuidKey, anchor.Uuid.ToString());
        PlayerPrefs.Save();
        label.text = "Якір табла: збережено";
        Debug.Log($"Anchor saved: {anchor.Uuid}");
        busy = false;
    }

    private async void Load(Guid uuid)
    {
        busy = true;
        label.text = "Якір табла: відновлення";

        var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(new[] { uuid }, unbound);
        if (!result.Success || unbound.Count == 0)
        {
            PlayerPrefs.DeleteKey(UuidKey);
            Fail($"Anchor load failed: {uuid}");
            return;
        }

        OVRSpatialAnchor.UnboundAnchor saved = unbound[0];
        if (!await saved.LocalizeAsync())
        {
            Fail($"Anchor localize failed: {uuid}");
            return;
        }

        saved.TryGetPose(out Pose pose);
        anchor = CreateAnchorObject(pose.position, pose.rotation);
        saved.BindTo(anchor);
        label.text = "Якір табла: відновлено";
        Debug.Log($"Anchor loaded: {uuid}");
        busy = false;
    }

    private void Erase()
    {
        if (anchor != null)
        {
            if (anchor.Created)
            {
                _ = anchor.EraseAnchorAsync();
            }
            Destroy(anchor.gameObject);
            anchor = null;
        }
        PlayerPrefs.DeleteKey(UuidKey);
    }

    private void Fail(string message)
    {
        label.text = "Якір табла: помилка";
        Debug.LogWarning(message);
        busy = false;
    }

    private static OVRSpatialAnchor CreateAnchorObject(Vector3 position, Quaternion rotation)
    {
        GameObject anchorObject = new GameObject("BoardSpatialAnchor");
        anchorObject.transform.SetPositionAndRotation(position, rotation);
        return anchorObject.AddComponent<OVRSpatialAnchor>();
    }
}
