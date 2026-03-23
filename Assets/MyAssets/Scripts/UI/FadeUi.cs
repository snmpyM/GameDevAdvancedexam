using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class FadeUi : MonoBehaviour
{
    public float duration = 3f;
    Image image => GetComponent<Image>();

    void Start()
    {
        StartCoroutine(StartFadeAfterShortDelay());
    }

    IEnumerator StartFadeAfterShortDelay()
    {
        yield return new WaitForSeconds(2);
        image.DOFade(0f, duration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => gameObject.SetActive(false));
    }
}