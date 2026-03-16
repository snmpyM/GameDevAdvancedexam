using UnityEngine;

public class AnyButton : MonoBehaviour
{
    [SerializeField] GameObject start;
    [SerializeField] GameObject menu;
    [SerializeField] AudioSource soundSource;
    [SerializeField] AudioClip clickAudio;
    void Update()
    {
        if (Input.anyKeyDown)
        {
            Change();
        }
    }

    void Change()
    {
        soundSource.PlayOneShot(clickAudio);
        start.SetActive(false);
        menu.SetActive(true);
    }
}