using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private Round _round;
    [SerializeField] private float _baseSpeed = 6f;
    [SerializeField] private float _speedBoostMultiplier = 1.6f;
    [SerializeField] private float _boostDuration = 5f;
    [SerializeField] private float _dashForce = 15f;
    [SerializeField] private float _dashCooldown = 2f;

    private Rigidbody _rigidbody;
    private PlayerInputReader _inputReader;
    private float _currentSpeed;
    private bool _isDashCoolingDown;

    private Coroutine _dashCooldownRoutine;
    private Coroutine _speedBoostRoutine;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _inputReader = GetComponent<PlayerInputReader>();
        _currentSpeed = _baseSpeed;
    }

    private void OnEnable()
    {
        _round.RoundEnded += DisableControl;
    }

    private void OnDisable()
    {
        _round.RoundEnded -= DisableControl;

        if (_dashCooldownRoutine != null)
        {
            StopCoroutine(_dashCooldownRoutine);
            _dashCooldownRoutine = null;
        }

        if (_speedBoostRoutine != null)
        {
            StopCoroutine(_speedBoostRoutine);
            _speedBoostRoutine = null;
        }
    }

    private void FixedUpdate()
    {
        Vector2 input = _inputReader.MoveInput;
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.forward = direction.normalized;
            Vector3 nextPosition = _rigidbody.position + direction * _currentSpeed * Time.deltaTime;
            _rigidbody.MovePosition(nextPosition);
        }

        if (_inputReader.TryConsumeDash())
        {
            TryDash(direction);
        }
    }

    public void ApplySpeedBoost()
    {
        if (_speedBoostRoutine != null)
        {
            StopCoroutine(_speedBoostRoutine);
        }

        _speedBoostRoutine = StartCoroutine(BoostSpeed());
    }

    private void TryDash(Vector3 direction)
    {
        if (_isDashCoolingDown)
        {
            return;
        }

        Vector3 dashDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
        _rigidbody.AddForce(dashDirection * _dashForce, ForceMode.Impulse);

        _dashCooldownRoutine = StartCoroutine(WaitDashCooldown());
    }

    private IEnumerator WaitDashCooldown()
    {
        _isDashCoolingDown = true;
        yield return new WaitForSeconds(_dashCooldown);
        _isDashCoolingDown = false;
        _dashCooldownRoutine = null;
    }

    private IEnumerator BoostSpeed()
    {
        _currentSpeed = _baseSpeed * _speedBoostMultiplier;
        yield return new WaitForSeconds(_boostDuration);
        _currentSpeed = _baseSpeed;
        _speedBoostRoutine = null;
    }

    private void DisableControl()
    {
        enabled = false;
    }
}
