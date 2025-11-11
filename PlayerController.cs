using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Required for TextMeshPro

public class PlayerController : MonoBehaviour
{
    bool hasKey = false;
    
    // Audio
    public AudioSource myAudioSource; 
    public AudioClip keyPickupSound;
    public AudioClip doorOpenSound;

    // UI
    public TextMeshProUGUI objectiveText;

    // Public variable for the next scene
    public string nextSceneName; 

    void Start()
    {
        // Set the objective text at the start of the level
        if (objectiveText != null)
        {
            objectiveText.text = "Find the Key";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            hasKey = true;
            
            // Play key sound
            if (myAudioSource != null && keyPickupSound != null)
            {
                myAudioSource.PlayOneShot(keyPickupSound);
            }

            // Update UI text
            if (objectiveText != null)
            {
                objectiveText.text = "KEY PICKED";
            }

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Door"))
        {
            // Check if we have the key
            if (hasKey)
            {
                // Set hasKey to false to prevent this from running multiple times
                hasKey = false; 

                if (myAudioSource != null && doorOpenSound != null)
                {
                    // If we have a sound, play it, then load the scene after a delay
                    myAudioSource.PlayOneShot(doorOpenSound);
                    Invoke("LoadNextScene", doorOpenSound.length);
                }
                else
                {
                    // If no sound, just load the scene
                    LoadNextScene();
                }
            }
        }
    }

    // This function is called by Invoke
    void LoadNextScene()
    {
        // Loads the scene name you typed into the Inspector
        SceneManager.LoadScene(nextSceneName);
    }
}
