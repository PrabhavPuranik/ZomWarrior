
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PlayerMovement : MonoBehaviour
{
    [Header("Player Info")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float swingForce = 30f;
    Animator animator;
   public Vector2 moveInput;
    Rigidbody2D rb2d;
    BoxCollider2D boxCollider2D;
    CapsuleCollider2D groundCheck;
    CircleCollider2D circleCollider2D;
    Hook[] hooks;
    PlayerCombat playerCombat;
    HealthManager healthManager;
    public Vector2 playerVelocity;


    public bool IsRunning;
    
    public float nextSwingTime = 0;
    [SerializeField] float swingRate = 0.4f;
    

    private void Awake()
    {
        // Get the necessary components
        animator = GetComponent<Animator>();
        rb2d = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        groundCheck = GetComponent<CapsuleCollider2D>();
        hooks = FindObjectsOfType<Hook>();
        playerCombat = GetComponent<PlayerCombat>();
       healthManager = FindObjectOfType<HealthManager>();
       circleCollider2D = GetComponent<CircleCollider2D>();
      
       // Hook up the scene loaded callback
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Initialize hooks array
        UpdateHooksArray();
       


    }
    private void OnDestroy()
    {
        // Unhook the scene loaded callback to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Clear and update the hooks array when a new scene is loaded
        UpdateHooksArray();
    }

    private void UpdateHooksArray()
    {
        hooks = FindObjectsOfType<Hook>();
    }
    
    private void Update()
    {
        if (!healthManager.isAlive) { return; }
        // Call methods to handle player's actions
        Run();
        FlipSprite();
        Roll();
    
        
        

    }
    private void LateUpdate() 
    {
        foreach(var hook in hooks)
        {
            if(hook.isSwinging)
            {
                Grab();         
            }
        }
    }
    


    private void OnMove(InputValue value)
    {
        if (!healthManager.isAlive) { return; }
        // Update the move input based on player's input
        moveInput = value.Get<Vector2>();
        

    }

    private void OnJump(InputValue value)
    {
        if (!healthManager.isAlive) { return; }
        // Check if the player can jump and set animation trigger if jump is initiated
        if (value.isPressed && boxCollider2D.IsTouchingLayers(LayerMask.GetMask("Platform")) &&
                                groundCheck.IsTouchingLayers(LayerMask.GetMask("Platform")))
        {

            animator.SetTrigger("Jump");
            rb2d.velocity += new Vector2(0, jumpSpeed);
           FindObjectOfType<AudioManager>().Play("Jump");  
        
        }

       
}

  



    private void Run()
    {

        // Move the player and handle running animation
        playerVelocity = new Vector2(moveInput.x * moveSpeed, rb2d.velocity.y);
        
        
        rb2d.velocity = playerVelocity;

        

        bool playerHasSpeed = Mathf.Abs(rb2d.velocity.x) > Mathf.Epsilon;
        // animator.SetBool("Grounded", playerHasSpeed);
        animator.SetBool("IsRunning", playerHasSpeed);
        if(playerHasSpeed && boxCollider2D.IsTouchingLayers(LayerMask.GetMask("Platform")))
        {
            IsRunning = true;
        }
        else
        {
            IsRunning = false;
        }

        if (!boxCollider2D.IsTouchingLayers(LayerMask.GetMask("Platform")))
        {
            animator.SetBool("Grounded", false);
        }
        else
        {
            animator.SetBool("Grounded", true);
        }
    }

    private void FlipSprite()
    {

        // Flip the player sprite based on movement direction
        bool playerHasSpeed = Mathf.Abs(rb2d.velocity.x) > Mathf.Epsilon;
        if (playerHasSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(rb2d.velocity.x), 1f);
        }
    }



    void Roll()
    {

         if (Input.GetKeyDown(KeyCode.LeftControl))
        {

            animator.SetTrigger("Roll");
            
        }

        if(animator.GetCurrentAnimatorStateInfo(0).IsName("Roll"))
        {
            circleCollider2D.enabled = true;
            boxCollider2D.enabled = false;
        }
        else
        {
            circleCollider2D.enabled = false;
            boxCollider2D.enabled = true;
        }


       


        // if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") || animator.GetCurrentAnimatorStateInfo(0).IsName("Fall"))
        // {
        //     boxCollider2D.enabled = true;
        //     circleCollider2D.enabled = false;
           
        // }

    }
   void Grab()
{
    if (hooks == null) { return; }

    if (Input.GetKeyDown(KeyCode.LeftShift))
    {
        
        

        // Vector2 swingDirection = new Vector2(10 , 10);
        if(Time.time >= nextSwingTime)
        {
        rb2d.AddForce(Vector2.up * swingForce , ForceMode2D.Impulse);
             
       
        
        animator.SetTrigger("Grab");
        nextSwingTime = Time.time + swingRate;

        }
        
        
    }
}
 


}
