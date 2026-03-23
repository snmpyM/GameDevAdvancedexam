using TreeEditor;
using UnityEngine;

public class WeaponLogic : MonoBehaviour
{
    [Header("Required")]
    [SerializeField] WeaponSO weaponInfo;
    [SerializeField] Transform projectileOrigin;

    [Header("UI Refrence")]
    [SerializeField] UiDataExample uIDataExample;

    void UpdateUI()
    {
        uIDataExample.UpdateAmmoCountUI(weaponInfo.ammoCount,weaponInfo.maxAmmo);
    }

    public void FireBullet()
    {
        switch (weaponInfo.projectileType)
        {
            case WeaponSO.ProjectileType.PhysicalProjectile:
                FireProjectile(weaponInfo.physicalProjectile);
                break;
            case WeaponSO.ProjectileType.Raycast:
                FireHitScan(weaponInfo.maxRayDistance,weaponInfo.hitLayers);
                break;
        }
        SubtractAmmo();
    }

    public void FireProjectile(GameObject projectile)
    {
        GameObject projectileClone = Instantiate(projectile,projectileOrigin.position,projectileOrigin.rotation);
        projectileClone?.GetComponent<ProjectileMovement>().SetVelocity(weaponInfo.ProjectileVelocity);
        projectileClone?.GetComponent<ProjectileDamage>().SetWeaponInfo(weaponInfo);
    }

    public void FireHitScan(float _distance, LayerMask _hitLayers)
    {
        RaycastHit hit = new RaycastHit();
        Ray ray = new Ray(projectileOrigin.position, projectileOrigin.forward);
        Debug.DrawRay(projectileOrigin.position,projectileOrigin.forward * 100,Color.paleVioletRed,0.5f,true);

        if (Physics.Raycast(ray, out hit, _distance, _hitLayers))
        {
            if(hit.collider.GetComponent<IDamagable>()==null) return;
            hit.collider?.GetComponent<IDamagable>().DoDamage(weaponInfo.projectileDamage,hit,ray);
        }
    }

    public void SubtractAmmo()
    {
        
        int tempAmmo = weaponInfo.ammoCount;
        tempAmmo -= weaponInfo.ammoCost;
        tempAmmo = Mathf.Clamp(tempAmmo,0,weaponInfo.maxAmmo);
        weaponInfo.ammoCount = tempAmmo;
        UpdateUI();
    }

    public void ReloadCompleted()
    {
        ResetAmmo();
    }

    void ResetAmmo()
    {
        int tempAmmo = weaponInfo.maxAmmo;
        tempAmmo = Mathf.Clamp(tempAmmo,0,weaponInfo.maxAmmo);
        weaponInfo.ammoCount = tempAmmo;
        UpdateUI();
    }
}
