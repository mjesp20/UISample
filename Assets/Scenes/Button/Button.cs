using UnityEngine;

public class Button : MonoBehaviour
{

    // All Buttons function off public functions
    // If you want a button to do something, you make a public function it calls
    // Lets make one
    public void OnClick()
    {
        // Whatever is in here will execute on button click
        // To make it function, drag this script onto an enabled gameobject, and drag that object reference into the OnClick list on the Button componenent
        // Let's make a button that makes our player take damage when they click it
        // There is only one gameobject with the tag "player", so we can find it pretty easily
        Player player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        // Now make our object reference do something
        player.TakeDamage(1);
    }

    // What if we wanted a button that makes another canvas object appear? like a settings menu?

    // First, since the settings menu is disabled by default, we cant fetch it like we did the player, instead we do the following
    [SerializeField] GameObject settingsMenu;
    // In the unity editor, we can now drag and drop the gameobject reference into our script
    // Lets make the function
    public void EnableSettingsMenu()
    {
        // We need to enable it from here. The settings menu will have its own X button to close it, so we only worry about enabling
        settingsMenu.SetActive(true);
    }

    void Start()
    {
        
    }
    void Update()
    {
        
    }
}
