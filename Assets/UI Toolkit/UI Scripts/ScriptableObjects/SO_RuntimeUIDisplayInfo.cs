using UnityEngine;

[CreateAssetMenu(fileName = "SO_GameInfo", menuName = "Scriptable Objects/SO_GameInfo")]
public class SO_RuntimeUIDisplayInfo : ScriptableObject
{
    public int TargetsToHit = 3;
    public ShotType CurrentProjectileType = ShotType.Triple;
    public int CurrentAmmoCount = 3;
    public int TotalAmmoAmount = 3;
    public float PowerPercentage = 0.0f;

    public int Score = 0;
}
