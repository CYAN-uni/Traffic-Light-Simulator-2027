using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaMenu : MonoBehaviour
{
    //FUNCION DE IR A Menu
    public void IrMenu()
    {
        SceneManager.LoadScene("Menu");
        //mensaje consola//
        Debug.Log("He cambiado de escena");
        //Debug.LogWarning("warning")//
        //Debug.LogError("error")//
    }   
}