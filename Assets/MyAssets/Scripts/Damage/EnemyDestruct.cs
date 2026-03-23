using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyDestruct : MonoBehaviour, IDamagable
{
    [SerializeField] int _health = 100;
    public int health {get{return _health;} set{_health = value;}}
    [SerializeField] GameObject destroyedState;
    [SerializeField] ParticleSystem bloodParticles;

    [Header("u can leave this empty if its not for a blockade")]
    [SerializeField] GameObject blockade;
    [SerializeField] bool enableInstead = false;
    AudioSource soundSource =>GetComponent<AudioSource>();
    [SerializeField] AudioClip[] audioList;

    public void DoDamage(int damagValue,RaycastHit hitpoint,Ray ray)
    {
        health-=damagValue;
        
        bloodParticles.transform.position = hitpoint.point;
        bloodParticles.transform.forward = hitpoint.normal;
        bloodParticles.Emit(30);
        soundSource.PlayOneShot(RandomAudio());

        if(health <= 0)
        {
            OnKill(ray);
        }
    }
    void OnKill(Ray ray)
    {
        KillCounter.Instance.AddKill(1);
        GameObject deadbody = Instantiate(destroyedState,transform.position,transform.rotation);
        deadbody.GetComponent<EnemyDead>().hit = ray;
        if(blockade != null && !enableInstead) Destroy(blockade);
        if(blockade != null && enableInstead) blockade.SetActive(true);
        Destroy(gameObject);
    }

    AudioClip RandomAudio()
    {
        int tempint = Random.Range(0,audioList.Length);
        return audioList[tempint];
    }
    //ignore
    public void DoDamage(int damagValue){}
}
