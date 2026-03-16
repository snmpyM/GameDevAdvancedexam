using UnityEngine;

public class ToggleCamera : MonoBehaviour
{
    enum CameraMode {FirstPerson, ThirdPerson}
    [SerializeField] CameraMode currentCameraMode = CameraMode.FirstPerson;

    [SerializeField] GameObject[] firstPersonObjects;
    [SerializeField] GameObject[] thirdPersonObjects;
    PlayerController getPlayerController => GetComponent<PlayerController>();

    void OnToggleCamera()
    {
        switch (currentCameraMode)
        {
            case CameraMode.FirstPerson:
                print("Switch to third person");
                SwapObj(true);
                currentCameraMode = CameraMode.ThirdPerson;
                getPlayerController.SetMoveMode(PlayerController.CameraMode.ThirdPerson);
                break;
            case CameraMode.ThirdPerson:
                print("Switch to first person");
                SwapObj(false);
                currentCameraMode = CameraMode.FirstPerson;
                getPlayerController.SetMoveMode(PlayerController.CameraMode.FirstPerson);
                break;
        }
    }

    void SwapObj(bool enableObj)
    {
        foreach(GameObject obj in thirdPersonObjects)
        {
            obj.SetActive(enableObj);
        }
        foreach(GameObject obj in firstPersonObjects)
        {
            obj.SetActive(!enableObj);
        }
    }
}
