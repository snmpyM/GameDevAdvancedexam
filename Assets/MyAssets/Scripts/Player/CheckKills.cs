using UnityEngine;

public class CheckKills : MonoBehaviour
{
    [SerializeField] int killsToContinue;

    void OnCollisionEnter(Collision other)
    {
        if (!other.collider.CompareTag("Player")) return;
        int checkKill = KillCounter.Instance.CheckKills();
        if(killsToContinue<=checkKill) Destroy(gameObject);

    }
}
