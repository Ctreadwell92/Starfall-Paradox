using UnityEngine;

[CreateAssetMenu(fileName = "SO_Projectile", menuName = "Scriptable Objects/SO_Projectile")]
public class SO_Projectile : ScriptableObject
{
    public ProjectileData projectileData;
}

[System.Serializable]
public class ProjectileData
{
    public float damage;
    public float mass;
    public float lifetime;

}