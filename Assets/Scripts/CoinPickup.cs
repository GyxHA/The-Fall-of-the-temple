using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 5;
    public float pickupRadius = 2f;
    public float floatAmplitude = 0.3f;
    public float floatSpeed = 2f;
    public float spinSpeed = 90f;

    public AudioClip collectSound;

    private Vector3 _startPos;
    private Transform _player;
    private bool _collected;

    void Start()
    {
        _startPos = transform.position;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;
    }

    void Update()
    {
        transform.position = _startPos + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);

        if (_collected || _player == null) return;

        Vector3 flat = _player.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= pickupRadius)
            Collect();
    }

    void Collect()
    {
        _collected = true;
        GameManager.Instance?.AddCoins(coinValue);
        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        Destroy(gameObject);
    }
}
