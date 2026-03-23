using UnityEngine;

public class ChekBossKIll : MonoBehaviour
{
    [SerializeField] GameObject boss;

    void OnCollisionEnter(Collision collision)
    {
        if (boss == null) Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (boss == null) Destroy(gameObject);
    }
}
