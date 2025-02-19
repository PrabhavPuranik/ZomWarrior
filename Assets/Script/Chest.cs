using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Chest : MonoBehaviour
{
    Transform player;
    [SerializeField] GameObject coin;
    float coinSpawnDuration = 0.5f;
    
   
    
    Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
       
    }

    private void Update() {
        if(Mathf.Abs(player.position.x - transform.position.x) <= 1.5f && Mathf.Abs(player.position.y - transform.position.y) <= 3)
        if(Input.GetKeyDown(KeyCode.W))
        {
            animator.SetBool("IsOpened" , true);
            if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Open"))
            {

                StartCoroutine(SpawnCoin(coinSpawnDuration));
            }
            
        }

             

    }

   IEnumerator SpawnCoin(float duration)
   {
    yield return new WaitForSecondsRealtime(duration);
    Instantiate(coin, new Vector2(transform.position.x , transform.position.y + 0.5f), Quaternion.identity);
    
   }

}
