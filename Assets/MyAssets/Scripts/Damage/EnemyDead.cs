using System;
using UnityEngine;

public class EnemyDead : MonoBehaviour, IDamagable
{
    int _health;
    public int health {get{return _health;} set{_health = value;}}
    [SerializeField] ParticleSystem bloodParticles;
    [SerializeField] int force;
    Rigidbody rb => GetComponent<Rigidbody>();
    public Ray hit;
    
    void Start()
    {
        rb.AddForce( hit.direction * force,ForceMode.Impulse);
    }

    public void DoDamage(int damagValue,RaycastHit hitpoint,Ray ray)
    {
        bloodParticles.transform.position = hitpoint.point;
        bloodParticles.transform.forward = hitpoint.normal;
        bloodParticles.Emit(30);
        rb.AddForce( -hit.direction * force,ForceMode.Impulse);
    }
    //ignore
    public void DoDamage(int damagValue){}

}
