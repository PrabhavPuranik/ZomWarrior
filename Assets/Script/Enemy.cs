using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Security;
using Unity.Burst;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Info")]
    [SerializeField] int maxHealth = 100;
    int currentHealth;
    
    public float enemyDamageAmount;
    [SerializeField] bool canRun;
    [SerializeField] bool canFly;
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float chaseDistance = 5f;
    float nextAttackTime = 0;
    [SerializeField] float attackRate = 0.5f;
    List<string> enemyAttacks = new List<string>
    {
        "Attack1", "Attack2"
    };
    [SerializeField] int enemyKillPoint;



    [Header("Extra Components")]
     Transform player;
    Transform attackLocation;
    [SerializeField] float enemyHitStopDuration = 0.05f;
    Animator animator;
    PlayerCombat playerCombat;
    HealthManager healthManager;
    ScoreManager scoreManager;

    bool waiting;
  





    private void Awake()
    {
        player = GameObject.FindWithTag("Player").transform;
        animator = GetComponent<Animator>();
        playerCombat = player.GetComponent<PlayerCombat>();
        healthManager = FindObjectOfType<HealthManager>();
        scoreManager = FindObjectOfType<ScoreManager>();
        attackLocation = player.Find("Enemy Attack Location");
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (!healthManager.isAlive) { return; }
        ChasePlayer();
        Attack();
     

    }
    

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            Die();
        }
        
    }

    // Chase the player if they are within the chase distance
    void ChasePlayer()
    {
        if (attackLocation != null)
        {
            if (UnityEngine.Vector2.Distance(transform.position, player.position) < chaseDistance)
            {
                UnityEngine.Vector2 directionToAttackLocation = (attackLocation.position - transform.position).normalized;
                // if (!canFly)
                

                    directionToAttackLocation.y = 0;
                
               
                

                // transform.localScale = new Vector3(directionToAttackLocation.x > 0 ? 1 : -1, 1, 1);

                // Flip the enemy sprite to face the player or attack location
              
                if(player.transform.position.x > transform.position.x )
                {
                    transform.localScale = new UnityEngine.Vector3(1 , 1 ,1);
                }
                else
                {
                    transform.localScale = new UnityEngine.Vector3(-1 , 1 ,1);
                }

                transform.Translate(directionToAttackLocation * moveSpeed * Time.deltaTime);

                if (canRun)
                {

                    animator.SetBool("IsRunning", true);
                }
            }
            else
            {
                if(canRun)
                animator.SetBool("IsRunning", false);
            }
        
            if(UnityEngine.Vector2.Distance(transform.position, player.position) <= 2)
            {
                if(canRun)
                {

                animator.SetBool("IsRunning" , false);
                }
            }
        
        }
    }

    // Perform an attack when the player is in range
    public void Attack()
    {
        if (UnityEngine.Vector2.Distance(transform.position, player.position) <= 2 /*&& Time.time >= nextAttackTime*/)
        {
            int randomIndex = Random.Range(0, enemyAttacks.Count);
            string randomAttack = enemyAttacks[randomIndex];
            animator.SetTrigger(randomAttack);
           
            // nextAttackTime = Time.time + attackRate;



        }
        



    }

    // method that can be called from an animation event
     void ApplyDamageToPlayer()
    {
        if (!healthManager.isAlive) { return; }
        // Damage the player when the animation event is triggered
        if (Mathf.Abs(transform.position.x - player.position.x) <= 2 && Mathf.Abs(transform.position.y - player.position.y) <= 1)
        {

            playerCombat.Hurt(enemyDamageAmount);
            Debug.Log("Player Health = " + healthManager.playerHealth);
            nextAttackTime = Time.time + attackRate;

        }




    }

    void ApplyHitStop()
    {
         
       
    
        if(waiting) {return;}
        Time.timeScale = 0;
        StartCoroutine(Wait(enemyHitStopDuration));
    

    

    }
    IEnumerator Wait(float duration)
    {
        waiting = true;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        waiting = false;
    }


    void Die()
    {
        animator.SetBool("IsDead", true);
        scoreManager.score += enemyKillPoint;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject , 5f);
        FindObjectOfType<AudioManager>().Play("EnemyDeath");
    }
}
