using System.Collections;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 25f;
    public float fireRate = 0.15f;
    public float range = 500f;
    public LayerMask shootMask = ~0;
    public int magazineSize = 30;
    public int reserveAmmo = 120;
    public float reloadTime = 1.8f;

    [Header("References")]
    public Camera fpsCam;
    public ParticleSystem muzzleFlash;
    public GameObject impactEffectPrefab;

    [Header("Audio")]
    public AudioClip gunshotClip;
    public AudioClip reloadClip;
    private AudioSource _audio;

    private int _currentAmmo;
    private float _nextFireTime;
    private bool _isReloading;

    void Start()
    {
        _currentAmmo = magazineSize;
        HUDManager.Instance?.UpdateAmmo(_currentAmmo, magazineSize, reserveAmmo);

        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
        _audio.spatialBlend = 0f;
        _audio.playOnAwake = false;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        if (_isReloading) return;

        if (Input.GetKeyDown(KeyCode.R) && _currentAmmo < magazineSize && reserveAmmo > 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= _nextFireTime)
        {
            if (_currentAmmo <= 0)
            {
                _nextFireTime = Time.time + 0.3f;
                return;
            }
            Shoot();
        }
    }

    void Shoot()
    {
        _currentAmmo--;
        _nextFireTime = Time.time + fireRate;

        if (muzzleFlash != null) muzzleFlash.Play();
        if (gunshotClip != null && _audio != null) _audio.PlayOneShot(gunshotClip);
        HUDManager.Instance?.UpdateAmmo(_currentAmmo, magazineSize, reserveAmmo);

        Camera cam = fpsCam != null ? fpsCam : Camera.main;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range, shootMask))
        {
            EnemyBase enemy = hit.collider.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                HUDManager.Instance?.ShowHitMarker();
            }

            if (impactEffectPrefab != null)
            {
                GameObject fx = Instantiate(impactEffectPrefab, hit.point,
                    hit.normal != Vector3.zero ? Quaternion.LookRotation(hit.normal) : Quaternion.identity);
                Destroy(fx, 1f);
            }
        }

        if (_currentAmmo <= 0 && reserveAmmo > 0)
            StartCoroutine(Reload());
    }

    IEnumerator Reload()
    {
        _isReloading = true;
        if (reloadClip != null && _audio != null) _audio.PlayOneShot(reloadClip);
        yield return new WaitForSeconds(reloadTime);

        int needed = magazineSize - _currentAmmo;
        int taken = Mathf.Min(needed, reserveAmmo);
        _currentAmmo += taken;
        reserveAmmo -= taken;
        _isReloading = false;

        HUDManager.Instance?.UpdateAmmo(_currentAmmo, magazineSize, reserveAmmo);
    }

    public void RefillAmmo()
    {
        reserveAmmo = magazineSize * 4;
        HUDManager.Instance?.UpdateAmmo(_currentAmmo, magazineSize, reserveAmmo);
    }
}
