using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
   ScoreManager scoreManager;
   HealthManager healthManager;
   GameObject player;

    private void Awake() {
        scoreManager = FindObjectOfType<ScoreManager>();
        healthManager = FindObjectOfType<HealthManager>();
        player = GameObject.FindWithTag("Player");
    }
    public void Play()
    {
        if(healthManager !=null && scoreManager !=null)
        {
        scoreManager.score = 00;
        healthManager.playerHealth = 100f;
         player.GetComponent<Animator>().Play("Idle");
        player.GetComponent<PlayerMovement>().moveInput = new Vector2(0,0);
        player.GetComponent<Transform>().localScale = new Vector3(1,1,1);
        healthManager.isAlive = true;

        }
        
        SceneManager.LoadSceneAsync(1);
        
    }

    public void Quit()
    {
        Application.Quit();
    }
}
