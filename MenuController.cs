using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // <-- NEW! Need this for the spacebar
using UnityEngine.SceneManagement; // <-- NEW! Need this to change scenes

public class MenuController : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // Check if the space key was pressed down this frame
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Load the "MainGame" scene.
            // This name MUST match your scene file name exactly!
            SceneManager.LoadScene("Level1");
        }
    }
}
