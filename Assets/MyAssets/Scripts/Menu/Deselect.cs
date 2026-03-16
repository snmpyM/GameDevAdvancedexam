using UnityEngine;
using UnityEngine.EventSystems;
public class Deselect : MonoBehaviour
{
    public void DeselectButton()
    {
        EventSystem.current.SetSelectedGameObject(null);
    } 

}
