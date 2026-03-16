using UnityEngine;
[CreateAssetMenu(fileName ="WeaponObject",menuName = "Inventory/create new weapon")]
public class WeaponSO : ScriptableObject
{
    
    public enum WeaponType{ScopeRifle, Shotgun, PlasmaRifle, Grenadelauncher};
    [Header("Weapon Type")]
    public WeaponType weaponType = WeaponType.ScopeRifle;

    [Header("Weapon Graphics")]
    public Sprite weaponSprite;
    public Color32 ammoBarColor;

    [Header("Weapon stats")]
    public float firedelay;
    public int maxAmmo;
    public int ammoCount;

    [Header("Projectile")]
    public int projectileDamage;
    public enum ProjectileType{Raycast, PhysicalProjectile}
    public ProjectileType projectileType = ProjectileType.Raycast;
    public float maxRayDistance = Mathf.Infinity;
    public GameObject physicalProjectile;
}
