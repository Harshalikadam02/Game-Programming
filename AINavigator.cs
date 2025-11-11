using UnityEngine;
using UnityEngine.AI; // Required for NavMesh
using UnityEngine.SceneManagement; // Required for loading scenes

public class AINavigator : MonoBehaviour
{
    // Public variables (can be set in Inspector, but we'll find them in Start)
    public NavMeshAgent agent;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the NavMeshAgent component attached to this enemy
        agent = GetComponent<NavMeshAgent>();
        
        // Find the GameObject in the scene that has the "Player" tag
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        // As long as we have a player and an agent,
        // continuously set the agent's destination to the player's position.
        if (agent != null && player != null)
        {
            agent.destination = player.transform.position;
        }
    }

    // This function runs automatically when this object's trigger
    // enters another object's collider.
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we entered has the "Player" tag
        if (other.CompareTag("Player"))
        {
            // If it's the player, load the "Lose" scene.
            SceneManager.LoadScene("Lose");
        }
    }
}