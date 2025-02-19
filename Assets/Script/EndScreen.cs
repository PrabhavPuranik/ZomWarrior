using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.InteropServices.WindowsRuntime;

public class EndScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI score_Text;
    ScoreManager scoreManager;
    HealthManager healthManager;
    GameObject player;
    


    private void Awake() {
        scoreManager = FindObjectOfType<ScoreManager>();
        healthManager = FindObjectOfType<HealthManager>();
        score_Text.text = "Score:  " + scoreManager.score;
        player = GameObject.FindWithTag("Player");
        
    }
    

    public void PlayAgain()
    {
        if(healthManager != null && scoreManager != null)
        {
        scoreManager.score = 00;
        healthManager.playerHealth = 100f;
        player.GetComponent<Animator>().Play("Idle");
        player.GetComponent<PlayerMovement>().moveInput = new Vector2(0,0);
        player.GetComponent<Transform>().localScale = new Vector3(1,1,1);
        // StartCoroutine(Wait(2f));
        healthManager.isAlive = true;

        
        
        }
        
        SceneManager.LoadSceneAsync(1);
        

        

    }


    public void MainMenu()
    {
        if(healthManager != null && scoreManager != null)
        {
        scoreManager.score = 0;
        healthManager.playerHealth = 100;

        }
        SceneManager.LoadSceneAsync("Main Menu");
        
    }

}
