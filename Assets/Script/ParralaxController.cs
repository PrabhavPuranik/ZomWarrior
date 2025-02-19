using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class ParralaxController : MonoBehaviour
{
   Transform cam; // Main Camera
   Vector3 camStartPos;
   float distance; // Distance between camera start position and its current position

   GameObject[] backgrounds;
   Material[] mat;
   float[] backSpeed;

   float farthestBack;

   [Range(0.01f, 0.1f)]
    [SerializeField] float parallaxSpeed;
    
   private void Start() {
    cam = Camera.main.transform;
    camStartPos = cam.position;

    int backCount = transform.childCount;
    mat = new Material[backCount];

    backSpeed = new float[backCount];

    backgrounds = new GameObject[backCount];

    for(int i  = 0; i < backCount; i++)
    {
        backgrounds[i] = transform.GetChild(i).gameObject;
        mat[i] = backgrounds[i].GetComponent<Renderer>().material;


    }
   
   BackSpeedCalculate(backCount);
   
   }

    void BackSpeedCalculate(int backCount)
    {
        for(int i = 0; i < backCount; i++)  // find the furthest background
        {
            if((backgrounds[i].transform.position.z - cam.position.z) > farthestBack)
            {
                farthestBack = backgrounds[i].transform.position.z - cam.position.z;
            }
        }
    
        for(int i = 0; i < backCount; i++) // set the speed of backgronds
        {
            backSpeed[i] = 1 - (backgrounds[i].transform.position.z - cam.position.z) / farthestBack;
        }
    
    
    
    }


    private void LateUpdate() {
            

        distance = cam.position.x - camStartPos.x;
        transform.position =new Vector3(cam.position.x , cam.position.y + 0.5f , 0);

        
        

        for(int i = 0; i < backgrounds.Length; i++)
        {
            float speed = backSpeed[i] * parallaxSpeed;
            mat[i].SetTextureOffset("_MainTex", new Vector2(distance , 0) * speed);
        }

    }







   

}
