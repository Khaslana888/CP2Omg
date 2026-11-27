using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMover))]
public class CrystalCollector : MonoBehaviour
{
    public event Action<int> CrystalCollected;

    private PlayerMover _playerMover;

    private void Awake()
    {
        _playerMover = GetComponent<PlayerMover>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Crystal crystal))
        {
            if (crystal.HasSpeedBoost)
            {
                _playerMover.ApplySpeedBoost();
            }

            CrystalCollected?.Invoke(crystal.ScoreReward);
            crystal.Collect();
        }
    }
}
