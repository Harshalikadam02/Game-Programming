using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;    // Need this for keyboard
using UnityEngine.SceneManagement;  // Need this to change scenes

public class ReturnToMenu : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // The project PDF says "press a key". Let's use the Space bar.
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Load the "Menu" scene. Make sure your scene is named "Menu"
            SceneManager.LoadScene("Menu");
        }
    }
}