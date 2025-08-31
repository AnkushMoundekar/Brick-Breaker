using System;
using UnityEngine;

public class UpgradeNotifier : MonoBehaviour
{
    public static event Action<Upgrades> OnUpgradeCatch;
    public Upgrades upgrade;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Paddle"))
        {
            OnUpgradeCatch?.Invoke(upgrade);
            Destroy(gameObject);
        }
        if (other.CompareTag("EndLine"))
        {
            Destroy(gameObject);
        }
    }
}
