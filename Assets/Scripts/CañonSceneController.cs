using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CañonSceneController : MonoBehaviour
{
    [Range(-30, -60)]
    public float cañonAngulo;
    [Range(100, 1000)]
    public float cañonFuerza;
    public Transform cañon;
    public Transform cañonPuntoSpawn;
    public Rigidbody capsulaProyectil;
    public Rigidbody esferaProyectil;
    public CamaraRatonRayCast camaraRatonRayCast;



    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      cañon.rotation = Quaternion.Euler(cañonAngulo, 0, 0);
        //Dispara el Objeto SeleccionadoS
        if (camaraRatonRayCast.SeleccionarObjeto != null)
        {

            //Mover el objeto a la casilla al punto de spawn
            camaraRatonRayCast.SeleccionarObjeto.transform.position = cañonPuntoSpawn.position;

            //Añadimos Fuerza al objeto
            camaraRatonRayCast.SeleccionarObjeto.AddForce(cañon.up * cañonFuerza);

            //Reiniciar Objecot Seleccionado
            camaraRatonRayCast.SeleccionarObjeto = null;
        }
    }
}
