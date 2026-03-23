using System;
using UnityEngine;

public class Desapear : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    void Update()
    {
        transform.localScale -= new Vector3(0.1f*Time.deltaTime,0.1f*Time.deltaTime,0.1f*Time.deltaTime);
        if(transform.localScale.x <= 0) Destroy(gameObject);
    }

}
