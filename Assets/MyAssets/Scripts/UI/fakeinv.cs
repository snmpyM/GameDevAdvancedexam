using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class fakeinv : MonoBehaviour
{
    [SerializeField] Transform inventoryObject;
    //[SerializeField] weaponUI[] weapon;
    [SerializeField] WeaponItem[] weapons;
    [SerializeField] WeaponItem selectedWeapon;
    [SerializeField] int index;
    [SerializeField] float switchDelayTimer = 1f;

    [SerializeField] UiDataExample uIDataExample;
    [SerializeField] AudioClip switchSound;
    [SerializeField] AudioSource soundSource;
    GameObject[] children;
    bool canSwitch = true;
    bool initialized = false;

    WeaponController GetWeaponController=>GetComponent<WeaponController>();

    void Start()
    {   if ( inventoryObject == null)
        {
          Debug.LogError("No inventoryObject refrence");
          return;  
        } 

        index = 0;
        selectedWeapon = weapons[index];

        children = inventoryObject.GetComponentsInChildren<GameObject>();
        InitilizeInventoryItems();

        uIDataExample.OnSeverInitializeSO(selectedWeapon.weaponInfo);
        GetWeaponController.UpdateWeapon(selectedWeapon.weaponGameObject);
        initialized = true;
    }

    void OnScroll(InputValue value)
    {
        if(!initialized) return;
        if (!canSwitch) return;

        float scrollDirection = value.Get<float>();
        index += (int)scrollDirection;

        index = index % weapons.Length;
        index = index < 0 ? weapons.Length -1 : index;

        selectedWeapon = weapons[index];
        soundSource.PlayOneShot(switchSound);
    
        StartCoroutine(SwitchDelay());
    }

    IEnumerator SwitchDelay()
    {
        canSwitch = false;
        yield return new WaitForSeconds(switchDelayTimer);
        canSwitch = true;
    }

    void InitilizeInventoryItems()
    {
        selectedWeapon.weaponGameObject.SetActive(true);

        foreach(GameObject child in children)
        {
            if(child == selectedWeapon.weaponGameObject) continue;
            child.SetActive(false);
        }
        uIDataExample.OnSeverInitializeSO(selectedWeapon.weaponInfo);
        GetWeaponController.UpdateWeapon(selectedWeapon.weaponGameObject);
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