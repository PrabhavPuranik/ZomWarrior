using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Hook : MonoBehaviour
{
   LineRenderer lineRenderer;
   DistanceJoint2D distanceJoint2D;
   Camera mainCamera; 
    GameObject grabpoint;
   public bool isSwinging = false;

//    Animator playerAnimator;
  PlayerMovement playerMovement;
   
    

    private void Awake() {
        lineRenderer = GetComponent<LineRenderer>();
        distanceJoint2D = GetComponent<DistanceJoint2D>();
        playerMovement = FindObjectOfType<PlayerMovement>();
        grabpoint = GameObject.FindWithTag("GrabPoint");
        // playerAnimator = playerMovement.gameObject.GetComponent<Animator>();
        
        
    }
    void Start()
    {
         distanceJoint2D.enabled = false;
         lineRenderer.positionCount = 2;
         
    }

    
    void Update()
    {
        
        Grappling();

    }

     void Grappling()
    {
        
        
        bool swingBound_x = MathF.Abs(transform.position.x - grabpoint.transform.position.x) <= 4;
        bool swingBound_y = MathF.Abs(transform.position.y - grabpoint.transform.position.y) <= 5;
        
        if(Input.GetKeyDown(KeyCode.LeftShift) && swingBound_x && swingBound_y && Time.time >= playerMovement.nextSwingTime  )
        {
            isSwinging = true;
            Vector2 grabPointPos = (Vector2)grabpoint.transform.position;
            distanceJoint2D.connectedAnchor = grabPointPos;
            lineRenderer.SetPosition(0, grabPointPos);
            lineRenderer.SetPosition(1, transform.position);
            distanceJoint2D.enabled = true;
            lineRenderer.enabled = true;
        }
        else if(Input.GetKeyUp(KeyCode.LeftShift) || !swingBound_x || !swingBound_y)
        {
            isSwinging = false;
            distanceJoint2D.enabled = false;
            lineRenderer.enabled = false;
        }
        if(distanceJoint2D.enabled && swingBound_x && swingBound_y)
        {
            Vector2 grabPointPos = (Vector2)grabpoint.transform.position;
            lineRenderer.SetPosition(0, grabPointPos);
        }
    
    }

    

}
