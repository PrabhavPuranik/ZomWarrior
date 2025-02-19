using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    public static InGameMenu Instance;
    
    private void Awake() {
        

        if(Instance == null)
        {
            Instance = this;
             DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        

       
    }

    
    public void ExitButtonOperation()
    {
       
        Debug.Log("Exit button clicked");
        SceneManager.LoadSceneAsync("Main Menu");
        
        


    }
}
