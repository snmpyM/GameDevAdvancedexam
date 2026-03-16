using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class Tween : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler , IPointerClickHandler
{
    [SerializeField] float wigelAngle = 15f;
    [SerializeField] float scale = 1.1f;
    [SerializeField] float offset = 50f;
    [SerializeField] AudioSource soundSource;
    [SerializeField] AudioClip[] hoverAudio;
    [SerializeField] AudioClip clickAudio;
    Vector3 startPosition;
    Vector2 startscale;

    void Awake()
    {
        startscale = transform.localScale;
        startPosition = transform.position;
        soundSource.playOnAwake = false;
        soundSource.loop = false;
    }

    void OnEnable()
    {
        transform.DOScale(startscale , 0.15f);
        transform.DOMoveX(startPosition.x, 0.15f);
    }

    void SelectionTween()
    {
        soundSource.PlayOneShot(clickAudio);
        Sequence selectSequence = DOTween.Sequence();
        selectSequence.Append(transform.DOScale(startscale * scale, 0.1f));
        selectSequence.Append(transform.DORotate(new Vector3(0,0,-wigelAngle),0.1f,RotateMode.Fast).SetEase(Ease.InOutBounce));
        selectSequence.Append(transform.DORotate(new Vector3(0,0,wigelAngle),0.1f,RotateMode.Fast).SetEase(Ease.InOutBounce));
        selectSequence.Append(transform.DORotate(new Vector3(0,0,0f),0.05f,RotateMode.Fast).SetEase(Ease.InOutBounce)); 

    }

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        transform.DOMoveX(startPosition.x - offset, 0.15f);
        soundSource.PlayOneShot(hoverAudio[Random.Range(0,hoverAudio.Length)]);
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        transform.DOScale(startscale , 0.15f);
        transform.DOMoveX(startPosition.x, 0.15f);
    }

    public void OnPointerClick(PointerEventData pointerEvent)
    {
        SelectionTween();
    }
}