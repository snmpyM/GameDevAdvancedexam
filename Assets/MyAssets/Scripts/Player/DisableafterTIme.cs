using UnityEngine;

public class DisableafterTIme : MonoBehaviour
{
    [SerializeField] public float apearTime;
    public float timer = 0;

    void OnEnable()
    {
        timer = 0;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= apearTime) gameObject.SetActive(false); 
    }
}
