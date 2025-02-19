using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition instance;
    [SerializeField] Animator transition_animator;
    LoadNextLevel loadNextLevel;

    
int nextScene;

    private void Awake() {
          if (instance == null)
        {

            instance = this;
           
        }

        else
        {
            Destroy(gameObject);
            return;
        }

    DontDestroyOnLoad(gameObject); 
    
         loadNextLevel = FindObjectOfType<LoadNextLevel>();
    
    }
    
  

   
    
    public IEnumerator LoadTransiton(float duration)
    {

        transition_animator.SetTrigger("Start");
        yield return new WaitForSecondsRealtime(duration);
        transition_animator.SetTrigger("End");
    
    }

}
