using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ItemRespawner : MonoBehaviour
{
    [SerializeField] private float minHeight = -2f;

    private Rigidbody body;
    private Transform spawnParent;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        spawnParent = transform.parent;
        spawnPosition = transform.localPosition;
        spawnRotation = transform.localRotation;
    }

    private void FixedUpdate()
    {
        if (body.position.y < minHeight)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        if (spawnParent != null)
        {
            transform.SetPositionAndRotation(spawnParent.TransformPoint(spawnPosition), spawnParent.rotation * spawnRotation);
        }
        else
        {
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        }
        Debug.Log(name + " respawned");
    }
}
