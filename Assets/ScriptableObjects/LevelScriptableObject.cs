using UnityEngine;

[CreateAssetMenu(fileName = "LevelScriptableObject", menuName = "Scriptable Objects/LevelScriptableObject")]
public class LevelScriptableObject : ScriptableObject
{
    public int heigth;
    public int width;
    public BrickData[] data;
}
[System.Serializable]
public struct BrickData
{
    public BrickColor color;
    public BrickType type;
}
public enum BrickColor
{
    Red,
    Blue,
    Green,
    White,
    Yellow,
}
public enum BrickType
{
    Normal,
    Special,
    None,
}