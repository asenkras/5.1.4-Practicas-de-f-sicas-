using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DetectorDiana : MonoBehaviour
{
    public float puntos;
    public static float totalPuntos = 0;
   
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        print("+ " + puntos);
        totalPuntos += puntos;
        print("Total: " + totalPuntos);
    }
}
