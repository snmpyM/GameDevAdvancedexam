using UnityEngine;
using UnityEngine.UIElements;

public class DestructableObject : MonoBehaviour, IDamagable
{
    [SerializeField] int _health =1;
    public int health {get{return _health;} set{_health = value;}}
    Rigidbody rb => GetComponent<Rigidbody>();

    public void DoDamage(int damagValue,RaycastHit hitpoint,Ray ray)
    {
        rb.AddForce( ray.direction * damagValue,ForceMode.VelocityChange);

    }
    //ignore
    public void DoDamage(int damagValue){}
}
