using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [SerializeField] GameObject weaponObject;
    WeaponAnimationController getWeaponController;
    PlayerController getPlayerController=>GetComponent<PlayerController>();

    public void UpdateWeapon(GameObject _weapon)
    {
        weaponObject = _weapon;
        InitializeWeapon();
    }

    void InitializeWeapon()
    {
        getWeaponController = weaponObject.GetComponent<WeaponAnimationController>();
    }

    public void OnAttack(InputValue context)
    {
        if(getWeaponController.GetFireState()) return;
        getWeaponController.FireWeapon(1);
    }

    public void OnMove(InputValue context)
    {
        getWeaponController.SetMoveSpeed(getPlayerController.currentSpeed);
    }

}
