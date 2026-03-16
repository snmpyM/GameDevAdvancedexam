using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class TextLoading : MonoBehaviour
{
    [SerializeField] TMP_Text textMesh;
    [SerializeField] int sceneName;
    float delay = .5f;

    void OnEnable()
    {
        StartCoroutine(changetext());
    }

    IEnumerator changetext()
    {
        yield return new WaitForSeconds(delay);
        textMesh.SetText("Loading .");
        yield return new WaitForSeconds(delay);
        textMesh.SetText("Loading . .");
        yield return new WaitForSeconds(delay);
        textMesh.SetText("Loading . . .");
        yield return new WaitForSeconds(delay);
        textMesh.SetText("Loading");
        yield return new WaitForSeconds(delay);
        textMesh.SetText("Loading .");
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
}
