using UnityEngine;
using DG.Tweening;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField] WeaponItem weapon;
    Vector3 startPosition;
    [SerializeField] float offset = 0.5f;
    [SerializeField] float animationDelay = 3f;
    [SerializeField] GameObject uiObject;
    [SerializeField] GameObject tpAudio;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip pickupSound;

    void Start()
    {
        startPosition = transform.position;
        transform.DOMoveY(startPosition.y + offset,animationDelay).SetLoops(-1,LoopType.Yoyo);
        transform.DORotate(new Vector3(0f,360f,0f), animationDelay, RotateMode.LocalAxisAdd).SetLoops(-1).SetEase(Ease.Linear);
    }

    void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        tpAudio.transform.position = transform.position;
        sound.PlayOneShot(pickupSound);
        fakeinv.instance.PickUpItem(weapon.weaponInfo);
        uiObject.SetActive(true);
        Destroy(gameObject);
    }
}
