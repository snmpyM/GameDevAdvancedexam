using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiDataExample : MonoBehaviour
{
    [SerializeField] Slider getSlider;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] Image getImage;
    [SerializeField] Image sliderImage;

    /*public void intializeUi(int _maxammo,int _ammoCount,Sprite _weaponSprite, float _firedelay)
    {
        maxAmmo = _maxammo;
        ammoCount = ammoCount == 0 ? maxAmmo : _ammoCount;
        getSlider.maxValue = maxAmmo;
        getSlider.value = ammoCount;
        getImage.sprite = _weaponSprite;
        fireDelay = _firedelay;
    }*/

    public void OnSeverInitializeSO(WeaponSO _weaponSO)
    {
        UpdateUI(_weaponSO.ammoCount,_weaponSO.maxAmmo,_weaponSO.weaponSprite,_weaponSO.ammoBarColor);
    }

    void UpdateUI(int _ammoCount, int _maxAmmo, Sprite _weaponSprite, Color32 _ammoBarColor)
    {
        if(_weaponSprite != null) getImage.sprite = _weaponSprite; sliderImage.color = _ammoBarColor;
        UpdateAmmoCountUI(_ammoCount,_maxAmmo);
    }

    public void UpdateAmmoCountUI(int _ammoCount, int _maxAmmo)
    {
        string combinedText = $"{_ammoCount:D2}/{_maxAmmo:D2}";
        ammoText.SetText(combinedText);
        getSlider.maxValue = _maxAmmo;
        getSlider.value = _ammoCount;
    }


    /*IEnumerator AmmoTest()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireDelay);

            ammoCount--;
            ammoCount = Mathf.Clamp(ammoCount,0,maxAmmo);
            getSlider.value = ammoCount;
            string combinedText = $"{ammoCount:D2}/{maxAmmotxt}";
            ammoText.SetText(combinedText);
            yield return null;  
        }
    }*/
}
