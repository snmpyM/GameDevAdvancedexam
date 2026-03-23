using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    WeaponSO weaponInfo;

    void OllisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<IDamagable>() == null) return;

        collision.gameObject.GetComponent<IDamagable>().DoDamage(weaponInfo.projectileDamage);
    }

    public void SetWeaponInfo(WeaponSO info)
    {
        weaponInfo = info;
    }
}
