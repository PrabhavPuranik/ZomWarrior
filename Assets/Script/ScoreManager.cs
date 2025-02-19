using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    [SerializeField] TextMeshProUGUI scoreText;
    public int score = 00;

    private void Awake() {
         if (Instance == null)
        {

            Instance = this;
            
        }

        else
        {
            Destroy(gameObject);
            return;
        }

       DontDestroyOnLoad(gameObject);
        
    }

    private void Update() {
        
        scoreText.text = "Score: " + score;

    }

   
}
