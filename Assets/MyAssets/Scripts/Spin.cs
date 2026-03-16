using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] float spinamount = 10f;
    void Update()
    {
        transform.Rotate(spinamount * Time.deltaTime, spinamount * Time.deltaTime, spinamount * Time.deltaTime);
    }
}
