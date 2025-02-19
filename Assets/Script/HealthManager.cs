using UnityEngine;



public class HealthManager : MonoBehaviour
{
    public static HealthManager Instance;
    public  float  playerHealth = 100f;
    public bool isAlive = true;
 


    
     [SerializeField] UnityEngine.UI.Image healthImage;


    private void Awake()
    {

        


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

    private void Update()
    {
        if(!isAlive) {return;}
        PlayerHealthBar();
        

    }





    public void PlayerHealthBar()
    {

        if(healthImage != null)
        {
        healthImage.fillAmount = playerHealth / 100f;

        }
        else
        {
            Debug.Log("healthimage is null");
        }

         
      

    }
     

    
}

