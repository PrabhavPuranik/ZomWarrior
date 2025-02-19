using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallDetection : MonoBehaviour
{
   GameObject player;

   PlayerCombat playerCombat;

   private void Awake() {
    player = GameObject.FindWithTag("Player");
   
    playerCombat = player.GetComponent<PlayerCombat>();
   }

   private void LateUpdate() {
    transform.position = new Vector2(player.transform.position.x, transform.position.y);
   }

   private void OnTriggerEnter2D(Collider2D other) {
    if(other.tag == "Player")
    {
        StartCoroutine(playerCombat.PlayerDie(1.3f));


   

    }
   }
   
   
}
