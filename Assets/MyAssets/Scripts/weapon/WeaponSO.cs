using UnityEngine;
[CreateAssetMenu(fileName ="WeaponObject",menuName = "Inventory/create new weapon")]
public class WeaponSO : ScriptableObject
{
    
    public enum WeaponType{Pistol, Shotgun, TommyGun, Grenadelauncher};
    [Header("Weapon Type")]
    public WeaponType weaponType = WeaponType.Pistol;
    public bool pickedup = false;

    [Header("Weapon Graphics")]
    public Sprite weaponSprite;
    public Color32 ammoBarColor;

    [Header("Weapon stats")]
    public float firedelay;
    public int maxAmmo;
    public int ammoCount;
    public int ammoCost;

    [Header("Projectile")]
    public int projectileDamage;
    public enum ProjectileType{Raycast, PhysicalProjectile}
    public ProjectileType projectileType = ProjectileType.Raycast;
    public LayerMask hitLayers;
    public float maxRayDistance = Mathf.Infinity;
    public GameObject physicalProjectile;
    public float ProjectileVelocity;
}
