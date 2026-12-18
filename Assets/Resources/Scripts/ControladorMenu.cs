using UnityEngine;

public class ControladorMenu : MonoBehaviour
{
    public GameObject panel;
    public bool estaEncendido;
    
        
    void Start()    
    {
        //apago el panel//
        panel.SetActive(false);
    }
    //funcion de alternar encendido del panel//
    public void ControlPanel()
    {
        //Condición == es comparar//
        if(estaEncendido == false)
        {
            estaEncendido = true;
            //enciende el panel//
            panel.SetActive(true);
            //lanzo un mensaje//
            Debug.Log("He abierto el panel");
        }
        else
        {
            estaEncendido = false;
            //enciende el panel//
            panel.SetActive(false);
            //lanzo un mensaje//
            Debug.Log("He cerrado el panel"); 
        }
    }
}
