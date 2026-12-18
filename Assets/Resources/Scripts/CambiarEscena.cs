using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaGameplay : MonoBehaviour
{
    //FUNCION DE IR A GAMEPLAY
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
        //mensaje consola//
        Debug.Log("He cambiado de escena");
        //Debug.LogWarning("warning")//
        //Debug.LogError("error")//
    }   
}
