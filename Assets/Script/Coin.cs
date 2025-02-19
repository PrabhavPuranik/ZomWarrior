using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{
    int coinValue = 10;
    CircleCollider2D circleCollider2D;
    ScoreManager scoreManager;

    private void Awake() {
        circleCollider2D = GetComponent<CircleCollider2D>();
        scoreManager = FindObjectOfType<ScoreManager>();

    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player")
        {
            FindObjectOfType<AudioManager>().Play("Coin");
            scoreManager.score += coinValue;
            Destroy(gameObject);
            Debug.Log("Coin Collected, Score increase by " + coinValue);

        }
    }
}
