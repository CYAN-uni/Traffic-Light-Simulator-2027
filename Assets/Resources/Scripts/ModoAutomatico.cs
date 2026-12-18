using UnityEngine;
// para las Corrutinas
using System.Collections;
// array con []
public class ModoAutomatico : MonoBehaviour

{
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine ApagarModoAutomatico;
    
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        //wait
        yield return new WaitForSeconds(1.5f);
        CambiarAmarillo();
        //wait
        yield return new WaitForSeconds(1.5f);
        CambiarVerde();
        //wait
        yield return new WaitForSeconds(1.5f);
        flag = false;
        RotarAutomatico();
    }
    // Llamo a la corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            flag = true;
            StartCoroutine(CorrutinaRotarAutomatico());
        }
        
    }
    public void Apagar_Automatico()
    {
        StopAllCoroutines();
    }

    public void CambiarRojo()
    {
        //Enciende el indice 0 del array de bloques, que es el rojo
        bloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }

    
}

    


