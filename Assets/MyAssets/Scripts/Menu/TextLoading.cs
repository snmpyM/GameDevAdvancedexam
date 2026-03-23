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
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            textMesh.SetText("Loading");
            yield return new WaitForSeconds(delay);
            textMesh.SetText("Loading .");
            yield return new WaitForSeconds(delay);
            textMesh.SetText("Loading . .");
            yield return new WaitForSeconds(delay);
            textMesh.SetText("Loading . . .");
            yield return new WaitForSeconds(delay);

            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
            }
        }


    }
}
