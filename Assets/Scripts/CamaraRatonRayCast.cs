using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraRatonRayCast : MonoBehaviour
{
    public Camera camara;
    public Rigidbody SeleccionarObjeto = null;
    


     void FixedUpdate()
    {
        RaycastHit hit;

        Ray ray = camara.ScreenPointToRay(Mouse.current.position.ReadValue());

        if(Physics.Raycast(ray, out hit))
        {
            Debug.DrawLine(camara.transform.position, hit.point, Color.red);   
        }
    }


    void Update()
    {
        RaycastHit hit;

        //Boton izquierdo del Raton
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if(Physics.Raycast(ray, out hit))
            {
                SeleccionarObjeto = hit.rigidbody;
            }
        }
        
    }
}
