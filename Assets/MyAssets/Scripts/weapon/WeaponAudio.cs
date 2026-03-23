using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponAudio : MonoBehaviour
{
    AudioSource audioSource => GetComponent<AudioSource>();
    [SerializeField] ParticleSystem fireParticles;
    [SerializeField] AudioClip metalClick;
    [SerializeField] AudioClip fire;
    [SerializeField] AudioClip[] shellCasing;
    [SerializeField] AudioClip inputmag;
    [SerializeField] AudioClip exitmag;
    [SerializeField] AudioClip trigger;

    void PlayAudio(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void PlayMetalClick()
    {
        PlayAudio(metalClick);
    }
    public void PlayFire()
    {
        PlayAudio(fire);
        fireParticles.Emit(1);
    }
    public void PlayTrigger()
    {
        PlayAudio(trigger);
    }
    public void PlayInputMag()
    {
        PlayAudio(inputmag);
    }
    public void PlayExitMag()
    {
        PlayAudio(exitmag);
    }
    public void PlayShellCasing()
    {
        int tempnum = Random.Range(0,shellCasing.Length);
        PlayAudio(shellCasing[tempnum]);
    }

}
