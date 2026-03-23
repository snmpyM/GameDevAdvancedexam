using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [SerializeField] WeaponItem weaponItem;
    
    WeaponAnimationController getWeaponAnimController;
    WeaponAudio getWeaponAudio;
    PlayerController getPlayerController=>GetComponent<PlayerController>();

    void LateUpdate()
    {
        if(getWeaponAnimController == null) return;
        getWeaponAnimController.SetMoveSpeed(getPlayerController.currentSpeed);
    }

    public void UpdateWeapon(WeaponItem _weapon)
    {
        weaponItem = _weapon;

        InitializeWeapon();
    }

    void InitializeWeapon()
    {
        getWeaponAnimController = weaponItem.weaponGameObject.GetComponent<WeaponAnimationController>();
        getWeaponAudio = weaponItem.weaponGameObject.GetComponent<WeaponAudio>();
    }

    public void OnAttack(InputValue context)
    {
        if(weaponItem.weaponInfo.ammoCount == 0)
        {
            getWeaponAudio.PlayTrigger();
            return;  
        } 
        if(getWeaponAnimController.GetFireState()) return;
        getWeaponAnimController.FireWeapon(1);
    }
    public void OnReload(InputValue context)
    {
        if(getWeaponAnimController.GetReloadState()) return;
        getWeaponAnimController.ReloadGun(1);
    }

}
