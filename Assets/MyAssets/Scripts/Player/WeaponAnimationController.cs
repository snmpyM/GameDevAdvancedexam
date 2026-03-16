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
            Debug.LogError("Animator refrence not set. do something");
            return;
        }
        if(getPlayerController == null)
        {
            Debug.LogError("PlayerController refrence not set. do something");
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
        bool fireGun=IntBasedBool(inputValue);
        animator.SetBool("_fire",fireGun);
    }

    public bool GetFireState()
    {
        return animator.GetBool("_fire");
    }

    bool IntBasedBool(int _value)
    {
        return _value == 1 ? true : false;
    }
}
