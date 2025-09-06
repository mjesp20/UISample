using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    // Unlike the button script, this script is placed on the "parent" of the button, which is the gameobject that contains the entire settings menu
    // Therefore, it is really easy to disable
    public void DisableSettingsMenu()
    {
        gameObject.SetActive(false);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
