using UnityEngine;
using UnityEngine.UIElements;

public interface IDamagable
{
    public int health{get; set;}
    public void DoDamage(int damagValue);
    public void DoDamage(int damagValue,RaycastHit hitpoint,Ray ray);
}
