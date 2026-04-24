using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance { get; private set; }

    [Header("Enemy Prefabs")]
    public GameObject crawlerPrefab;
    public GameObject jumperPrefab;
    public GameObject bossPrefab;
    public GameObject spitterPrefab;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Treasure Chest")]
    public GameObject chestPrefab;
    public Transform[] chestSpawnPoints;

    [Header("VFX")]
    public GameObject spawnVFXPrefab;

    [Header("Wave Settings")]
    public int baseEnemyCount = 5;
    public float timeBetweenSpawns = 0.5f;
    public float intermissionDuration = 15f;

    private int _currentWave = 0;
    private int _enemiesAlive = 0;
    private bool _waveActive = false;
    private GameObject _activeChest;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(StartNextWave());
    }

    public void OnEnemyDied()
    {
        _enemiesAlive--;
        if (_enemiesAlive <= 0 && _waveActive)
        {
            _waveActive = false;
            StartCoroutine(WaveComplete());
        }
    }

    IEnumerator WaveComplete()
    {
        // Slow-mo on last kill
        Time.timeScale = 0.2f;
        yield return new WaitForSecondsRealtime(0.8f);
        Time.timeScale = 1f;

        HUDManager.Instance?.ShowWaveAnnouncement("Wave " + _currentWave + " Complete!");
        yield return new WaitForSeconds(2f);

        StartCoroutine(Intermission());
    }

    IEnumerator Intermission()
    {
        SpawnChest();

        float timer = intermissionDuration;
        while (timer > 0f)
        {
            HUDManager.Instance?.ShowIntermissionTimer(Mathf.CeilToInt(timer));
            timer -= Time.deltaTime;
            yield return null;
        }
        HUDManager.Instance?.HideIntermissionTimer();
        StartCoroutine(StartNextWave());
    }

    void SpawnChest()
    {
        if (chestPrefab == null) return;
        if (_activeChest != null) Destroy(_activeChest);

        Transform[] points = (chestSpawnPoints != null && chestSpawnPoints.Length > 0)
            ? chestSpawnPoints : spawnPoints;

        if (points == null || points.Length == 0) return;

        Transform spot = points[Random.Range(0, points.Length)];
        _activeChest = Instantiate(chestPrefab, spot.position, spot.rotation);
    }

    void DestroyChest()
    {
        if (_activeChest == null) return;
        ShopManager.Instance?.CloseShop();
        Destroy(_activeChest);
        _activeChest = null;
    }

    IEnumerator StartNextWave()
    {
        DestroyChest();
        _currentWave++;
        GameManager.Instance?.SetWave(_currentWave);
        HUDManager.Instance?.ShowWaveAnnouncement("Wave " + _currentWave);
        yield return new WaitForSeconds(2f);

        yield return SpawnWave(_currentWave);
        _waveActive = true;
    }

    IEnumerator SpawnWave(int wave)
    {
        List<GameObject> enemies = BuildWaveList(wave);
        _enemiesAlive = enemies.Count;

        foreach (GameObject prefab in enemies)
        {
            if (prefab == null) continue;
            Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(prefab, sp.position, sp.rotation);
            if (spawnVFXPrefab != null)
            {
                GameObject vfx = Instantiate(spawnVFXPrefab, sp.position, Quaternion.identity);
                Destroy(vfx, 2f);
            }
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    List<GameObject> BuildWaveList(int wave)
    {
        List<GameObject> list = new List<GameObject>();
        int total = baseEnemyCount + (wave - 1) * 2;

        for (int i = 0; i < total; i++)
        {
            float r = Random.value;

            if (wave >= 4 && r < 0.25f && spitterPrefab != null)
                list.Add(spitterPrefab);
            else if (wave >= 3 && r < 0.25f && bossPrefab != null)
                list.Add(bossPrefab);
            else if (wave >= 2 && r < 0.35f && jumperPrefab != null)
                list.Add(jumperPrefab);
            else
                list.Add(crawlerPrefab);
        }

        return list;
    }
}
