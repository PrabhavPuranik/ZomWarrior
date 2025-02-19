using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CinemachineBrainManager : MonoBehaviour
{
    CinemachineStateDrivenCamera stateDrivenCamera;
    GameObject player;
   private void Awake() {
    // Assuming your script is attached to the parent object
        Transform childTransform = transform.GetChild(1);

        player = GameObject.FindWithTag("Player");

        // Check if the childTransform is not null before using it
        if (childTransform != null)
        {
            // Assign the CinemachineStateDrivenCamera directly
            stateDrivenCamera = childTransform.GetComponent<CinemachineStateDrivenCamera>();

            // Check if the stateDrivenCamera is not null before using it
            if (stateDrivenCamera != null)
            {
                stateDrivenCamera.Follow = player.transform;
            }
            else
            {
                Debug.LogError("CinemachineStateDrivenCamera component not found on the specified child.");
            }
        }
        else
        {
            Debug.LogError("Child not found at index 1.");
        }
    }
}

   

