using System.Diagnostics.Contracts;
using UnityEngine;
public enum UpgradeType
{
    Length,
    Speed,
    Multiply
}

[CreateAssetMenu(fileName = "Upgrades", menuName = "Scriptable Objects/Upgrades")]
public class Upgrades : ScriptableObject
{
    public UpgradeType type;
    [Range(0.5f, 1.5f)] public float paddleLengthMultiplier;
    public int multiplyBalls;
    [Range(0.5f, 1.5f)] public float ballSpeed;
    [Range(5f, 12f)] public float duration;
    public Color upgradeColor;
    
}
