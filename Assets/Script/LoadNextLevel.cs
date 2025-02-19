using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextLevel : MonoBehaviour
{

    // SceneTransition sceneTransition;
   
  
    private void Awake() {
        // sceneTransition = FindObjectOfType<SceneTransition>();
       
        
    }


    
    private void OnTriggerEnter2D(Collider2D other)
    {

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (other.tag == "Player")
        {
            
            
            FindObjectOfType<AudioManager>().Play("Exit");
            StartCoroutine(loadNextScene(nextScene));
        


        }



    }

    IEnumerator loadNextScene(int nextScene)
    {
        yield return new WaitForSecondsRealtime(0.7f);
       
       SceneManager.LoadSceneAsync(nextScene);

       yield return new WaitForSecondsRealtime(0.5f);
       
        
       
        
        
    }

    

}
