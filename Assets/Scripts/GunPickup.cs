using UnityEngine;

public class GunPickup : MonoBehaviour
{
    [Header("Hold Position (relative to camera)")]
    public Vector3 holdPosition = new Vector3(0.3f, -0.4f, 0.6f);
    public Vector3 holdRotation = new Vector3(-90f, -90f, 0f);
    public Vector3 holdScale = new Vector3(40f, 40f, 40f);

    [Header("Float & Spin")]
    public float floatAmplitude = 0.15f;
    public float floatSpeed = 1.5f;
    public float spinSpeed = 90f;
    public float pickupRadius = 3f;

    private Vector3 _startPos;
    private bool _ready;
    private Transform _player;

    void Start()
    {
        _startPos = transform.position;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            _player = playerObj.transform;
        else
            Debug.LogError("GunPickup: No GameObject with tag 'Player' found!");

        Invoke(nameof(SetReady), 0.5f);
    }

    void SetReady() => _ready = true;

    void Update()
    {
        transform.position = _startPos + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);

        if (!_ready || _player == null) return;

        // Use flat XZ distance so height difference doesn't block pickup
        Vector3 flat = _player.position - transform.position;
        flat.y = 0;
        float dist = flat.magnitude;
        if (dist <= pickupRadius)
            PickUp();
    }

    void PickUp()
    {
        Camera cam = _player.GetComponentInChildren<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        // Disable all colliders so raycast doesn't hit the gun itself
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        transform.SetParent(cam.transform);
        transform.localPosition = holdPosition;
        transform.localRotation = Quaternion.Euler(holdRotation);
        transform.localScale = holdScale;

        GunController gun = GetComponent<GunController>();
        if (gun == null) gun = gameObject.AddComponent<GunController>();
        gun.fpsCam = cam;
        gun.enabled = true;

        Destroy(this);
    }
}
