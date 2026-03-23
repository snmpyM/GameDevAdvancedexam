using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System.Collections;

public class blockedcutscene : MonoBehaviour
{
    [SerializeField] GameObject tpPoint;
    [SerializeField] Transform focusPoint;
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 2f;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip SoundClip;
    [Header("player info so he stays locked in place")]
    [SerializeField] GameObject playerCamera;
    [SerializeField] GameObject cinemachinedisable;
    [SerializeField] GameObject player;
    [SerializeField] PlayerController controler;
    [SerializeField] Rigidbody playerRb;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        TurnOffPlayer();
        TurnEnemy();
        sound.PlayOneShot(SoundClip);
        playerCamera.transform.DOLookAt(focusPoint.position,0.3f);
        StartCoroutine(Enableaftertime());
        fadeImage.gameObject.SetActive(true);
        fadeImage.DOFade(1f, fadeDuration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => TpAndFade());
    }
    IEnumerator Enableaftertime()
    {
        yield return new WaitForSeconds(fadeDuration);
        cinemachinedisable.SetActive(true);
        controler.enabled = true;
        TurnEnemy();
    }
    
    void TpAndFade()
    {
        player.transform.position = tpPoint.transform.position;
        fadeImage.DOFade(0f, fadeDuration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => fadeImage.gameObject.SetActive(false));
    }

    void TurnOffPlayer()
    {
       cinemachinedisable.SetActive(false);
        controler.enabled = false;
        playerRb.linearVelocity = new Vector3(0,0,0); 
    }
    void TurnEnemy()
    {
        focusPoint.LookAt(player.transform);
    }
}
