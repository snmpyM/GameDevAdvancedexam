using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class fakeinv : MonoBehaviour
{
    [SerializeField] GameObject inventoryObject;
    //[SerializeField] weaponUI[] weapon;
    [SerializeField] WeaponItem[] weapons;
    [SerializeField] WeaponItem selectedWeapon;
    [SerializeField] int index;
    [SerializeField] float switchDelayTimer = 1f;

    [SerializeField] UiDataExample uIDataExample;
    [SerializeField] AudioClip switchSound;
    [SerializeField] AudioSource soundSource;
    Transform[] children;
    bool canSwitch = true;
    bool initialized = false;

    WeaponController GetWeaponController=>GetComponent<WeaponController>();
    PlayerController GetPlayerController=>GetComponent<PlayerController>();

    static public fakeinv instance;

    void Awake()
    {
        if(instance != null) Destroy(this);
        else instance = this;
    }

    void Start()
    {   if ( inventoryObject == null)
        {
          Debug.LogError("No inventoryObject refrence");
          return;  
        } 

        index = 0;
        selectedWeapon = weapons[index];

        children = inventoryObject.GetComponentsInChildren<Transform>();
        InitilizeInventoryItems();

        uIDataExample.OnSeverInitializeSO(selectedWeapon.weaponInfo);
        GetWeaponController.UpdateWeapon(selectedWeapon);
        initialized = true;
    }

    void OnScroll(InputValue value)
    {
        if(!initialized) return;
        if (!canSwitch) return;

        float scrollDirection = value.Get<float>();
        int overloadcheck = 0;
        SwapGun(scrollDirection,overloadcheck);

        soundSource.PlayOneShot(switchSound);
        InitilizeInventoryItems();
    
        StartCoroutine(SwitchDelay());
    }

    void SwapGun(float scrollDirection,int check)
    {
        index += (int)scrollDirection;

        index = index % weapons.Length;
        index = index < 0 ? weapons.Length -1 : index;

        selectedWeapon = weapons[index];
        check++;
        if (!selectedWeapon.weaponInfo.pickedup)
        {
            if(check >=10) return;
            SwapGun(scrollDirection,check);
        }
    }

    IEnumerator SwitchDelay()
    {
        canSwitch = false;
        yield return new WaitForSeconds(switchDelayTimer);
        canSwitch = true;
    }

    void InitilizeInventoryItems()
    {
        selectedWeapon.weaponGameObject.SetActive(false);

        foreach(WeaponItem weaponItem in weapons)
        {
            if(weaponItem == selectedWeapon)
            {
                if (selectedWeapon.weaponInfo.pickedup)
                {  
                    weaponItem.weaponGameObject.SetActive(true);
                    continue;
                }
            }
            weaponItem.weaponGameObject.SetActive(false);
        }
        uIDataExample.OnSeverInitializeSO(selectedWeapon.weaponInfo);
        GetWeaponController.UpdateWeapon(selectedWeapon);
        GetPlayerController.UpdateWeapon(selectedWeapon);
    }

    public void PickUpItem(WeaponSO weapon)
    {
        int _index = 0;
        foreach(WeaponItem weaponItem in weapons)
        {
            if(weaponItem.weaponInfo == weapon)
            {
                weaponItem.weaponInfo.pickedup = true;
                selectedWeapon = weaponItem;  
                index = _index;
            }
            _index++;
        }

        InitilizeInventoryItems();
    }
}

#region ScriptObject + GameObject wrapper
[Serializable]
public class WeaponItem
{
    public WeaponSO weaponInfo;
    public GameObject weaponGameObject;
}


#endregion

/*[Serializable]
public class weaponUI
{
    public int _maxammo;
    public int _ammoCount;
    public Sprite _weaponSprite;
    public float _firedelay;
}*/