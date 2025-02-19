using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
  Material mat;
  float distance;
  
  [Range(0f, .5f)]
  [SerializeField] float speed = 0.2f;

  private void Start() 
  {
    mat = GetComponent<Renderer>().material;

    
  }
  private void Update() {
    distance += Time.deltaTime * speed;
    mat.SetTextureOffset("_MainTex", Vector2.right * distance);
  }

}
