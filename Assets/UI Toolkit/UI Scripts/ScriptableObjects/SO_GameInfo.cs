using UnityEngine;

[CreateAssetMenu(fileName = "SO_GameInfo", menuName = "Scriptable Objects/SO_GameInfo")]
public class SO_GameInfo : ScriptableObject
{
    public int TargetsToHit = 3;
    public ShotType CurrentType = ShotType.Triple;
    public int CurrentAmmoCount = 3;
    public int TotalAmmoAmount = 3;

    public int Score = 0;
}
