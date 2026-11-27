using System.Collections;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [SerializeField] private Round _round;
    [SerializeField] private Crystal _regularCrystalPrefab;
    [SerializeField] private Crystal _goldenCrystalPrefab;
    [SerializeField] private float _goldenCrystalChance = 0.2f;
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private int _maxCrystalCount = 8;
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(18f, 18f);
    [SerializeField] private float _spawnHeightOffset = 1f;

    private int _activeCrystalCount;
    private Coroutine _spawnRoutine;

    private void OnEnable()
    {
        _round.RoundEnded += StopSpawning;
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        _round.RoundEnded -= StopSpawning;
        StopSpawning();
    }

    private IEnumerator SpawnLoop()
    {
        WaitForSeconds spawnDelay = new WaitForSeconds(_spawnInterval);

        while (true)
        {
            yield return spawnDelay;

            if (_activeCrystalCount < _maxCrystalCount)
            {
                SpawnCrystal();
            }
        }
    }

    private void SpawnCrystal()
    {
        float halfWidth = _spawnAreaSize.x * 0.5f;
        float halfDepth = _spawnAreaSize.y * 0.5f;

        float randomLocalX = Random.Range(-halfWidth, halfWidth);
        float randomLocalZ = Random.Range(-halfDepth, halfDepth);

        Vector3 localSpawnPosition = new Vector3(randomLocalX, _spawnHeightOffset, randomLocalZ);
        Vector3 worldSpawnPosition = transform.TransformPoint(localSpawnPosition);

        Crystal prefabToSpawn = Random.value < _goldenCrystalChance
            ? _goldenCrystalPrefab
            : _regularCrystalPrefab;

        Crystal spawnedCrystal = Instantiate(prefabToSpawn, worldSpawnPosition, transform.rotation);
        spawnedCrystal.Disappeared += OnCrystalDisappeared;

        _activeCrystalCount++;
    }

    private void OnCrystalDisappeared(Crystal crystal)
    {
        crystal.Disappeared -= OnCrystalDisappeared;
        _activeCrystalCount--;
    }

    private void StopSpawning()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }
}
