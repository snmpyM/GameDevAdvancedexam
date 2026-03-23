using System;
using UnityEngine;

public class WeaponAnimationController : MonoBehaviour
{
    Animator animator=>GetComponent<Animator>();
    [SerializeField] PlayerController getPlayerController;
    bool initialized = false;


    void Start()
    {
        if (animator == null)
        {
            return;
        }
        if(getPlayerController == null)
        {
            return;
        }     
        initialized = true;
    }

    public void SetMoveSpeed(float speed)
    {
        if(!initialized) return;
        animator.SetFloat("_moveSpeed",speed);
    }

    public void FireWeapon(int inputValue)
    {
        if(!initialized) return;
        bool fireGun=IntBasedBool(inputValue);
        animator.SetBool("_fire",fireGun);
    }

    public void ReloadGun(int inputValue)
    {
        if(!initialized) return;
        bool reload=IntBasedBool(inputValue);
        animator.SetBool("_reload",reload);
    }

    public bool GetReloadState()
    {
        return animator.GetBool("_reload");
    }

    public bool GetFireState()
    {
        return animator.GetBool("_fire");
    }

    public void SetJumpState(bool state)
    {
        if(!initialized) return;
        animator.SetBool("_grounded",state);
    }

    public void SetJumpDirection(float _value)
    {
        if(!initialized) return;
        animator.SetFloat("_jumpDirection",_value);
    }

    bool IntBasedBool(int _value)
    {
        
        return _value == 1 ? true : false;
    }
}
