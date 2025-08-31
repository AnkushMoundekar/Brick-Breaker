using UnityEngine;

public class DropRandomUpgrade : MonoBehaviour
{
    [SerializeField] Upgrades[] upgrades;
    [SerializeField] GameObject upgradePrefab;
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Ball"))
        {
            int idx = Random.Range(0, upgrades.Length);
            Vector2 position = other.transform.position;
            GameObject upgd = Instantiate(upgradePrefab, position, Quaternion.identity);
            SpriteRenderer sr = upgd.GetComponent<SpriteRenderer>();
            sr.color = upgrades[idx].upgradeColor;
            upgd.GetComponent<UpgradeNotifier>().upgrade = upgrades[idx];
            
        }
    }
}
