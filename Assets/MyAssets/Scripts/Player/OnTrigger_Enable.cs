using TMPro;
using UnityEngine;

public class OnTrigger_Enable : MonoBehaviour
{
    [Header("If dialog trigger object to enable = dialog ui, if not leave dialogText empty")]
    [SerializeField] GameObject objectToEnable;
    [SerializeField] string dialogText;
    [SerializeField] float dialogTime;
    [SerializeField] bool oneTimeChat;

    void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        objectToEnable.SetActive(true);

        if(!string.IsNullOrEmpty(dialogText))
        {
            TMP_Text dialog = objectToEnable.GetComponent<TMP_Text>();
            DisableafterTIme timescript = objectToEnable.GetComponent<DisableafterTIme>();
            timescript.timer = 0;
            timescript.apearTime = dialogTime;
            dialog.SetText(dialogText);
            
        }

        if(oneTimeChat) Destroy(gameObject);
    }
}