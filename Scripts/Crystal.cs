using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Crystal : MonoBehaviour
{
    [SerializeField] private int _scoreReward = 10;
    [SerializeField] private bool _hasSpeedBoost = false;
    [SerializeField] private float _spawnDuration = 0.5f;
    [SerializeField] private float _rotationSpeed = 90f;
    [SerializeField] private float _lifetime = 10f;
    [SerializeField] private float _warningDuration = 2f;
    [SerializeField] private float _blinkInterval = 0.2f;

    public event Action<Crystal> Disappeared;

    private MeshRenderer _meshRenderer;
    private Vector3 _targetScale;
    private bool _isCollected;

    private Coroutine _lifecycleRoutine;

    public int ScoreReward => _scoreReward;
    public bool HasSpeedBoost => _hasSpeedBoost;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    private void OnEnable()
    {
        _lifecycleRoutine = StartCoroutine(RunLifecycle());
    }

    private void OnDisable()
    {
        if (_lifecycleRoutine != null)
        {
            StopCoroutine(_lifecycleRoutine);
            _lifecycleRoutine = null;
        }
    }

    private void Update()
    {
        transform.Rotate(0f, _rotationSpeed * Time.deltaTime, 0f);
    }

    public void Collect()
    {
        if (_isCollected)
        {
            return;
        }

        _isCollected = true;
        FinishExistence();
    }

    private IEnumerator RunLifecycle()
    {
        yield return StartCoroutine(Grow());

        float safeLifetime = Mathf.Max(0f, _lifetime - _warningDuration);
        yield return new WaitForSeconds(safeLifetime);

        yield return StartCoroutine(Blink());

        FinishExistence();
    }

    private IEnumerator Grow()
    {
        float timer = 0f;

        while (timer < _spawnDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / _spawnDuration);
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, progress);
            yield return null;
        }

        transform.localScale = _targetScale;
    }

    private IEnumerator Blink()
    {
        float timer = 0f;
        WaitForSeconds blinkDelay = new WaitForSeconds(_blinkInterval);

        while (timer < _warningDuration)
        {
            _meshRenderer.enabled = !_meshRenderer.enabled;
            yield return blinkDelay;
            timer += _blinkInterval;
        }

        _meshRenderer.enabled = true;
    }

    private void FinishExistence()
    {
        Disappeared?.Invoke(this);
        Destroy(gameObject);
    }
}
