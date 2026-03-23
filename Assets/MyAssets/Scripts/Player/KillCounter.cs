using TMPro;
using UnityEngine;

public class KillCounter : MonoBehaviour
{
    int killAmount;
    [SerializeField] TMP_Text killCountUI;
    [SerializeField] TMP_Text dialogUi;

    public static KillCounter Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        killAmount = 0;
        UpdateKillUI();
    }

    public void AddKill(int newkill)
    {
        killAmount += newkill;
        UpdateKillUI();
    }

    public int CheckKills()
    {
        return killAmount;
    }

    void UpdateKillUI()
    {
        killCountUI.SetText(killAmount.ToString());
    }

    //void Check
}
