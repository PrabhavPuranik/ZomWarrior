using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawn : MonoBehaviour
{
    public static PlayerSpawn Instance;
    Transform spawnPoint;
    GameObject player;

    private void Awake() {
        if(Instance == null)
        {
            Instance = this;
            
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);

        // Register the method to be called whenever a scene is loaded
        SceneManager.sceneLoaded += OnSceneLoaded;

        player = GameObject.FindWithTag("Player");


    }
    // This method will be called whenever a new scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find the spawn point in the new scene by tag
        spawnPoint = GameObject.FindWithTag("SpawnPoint").transform;

        // Check if the spawn point is found
        if (spawnPoint != null)
        {
            // Spawn the player at the spawn point
            SpawnPlayer();
        }
        else
        {
            Debug.LogError("SpawnPoint not found in the scene: " + scene.name);
        }
    }

    private void SpawnPlayer()
    {
        // Instantiate or move the player to the spawn point position
        // You can instantiate a new player object or move the existing one
        // Assuming your player has a script with a method like MoveToPosition
        // PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        

        if (player != null)
        {
            player.transform.position = spawnPoint.position;
        }
        else
        {
            Debug.LogError("PlayerMovement script not found!");
        }
    }

    // Unsubscribe from the event when this script is destroyed
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

       

  
}
