using UnityEngine;
using System.Collections;

public class CambiarModos : MonoBehaviour
{
    public ModoAutomatico ModoAuto;
    public bool flag2;
    public GameObject Manual_Button;
    public GameObject Auto_Button;
    public GameObject UI_BotonRojo;
    public GameObject UI_BotonAmarillo;
    public GameObject UI_BotonVerde;

    public void CambiarManual()
    {

        ModoAuto.CambiarRojo();
        Manual_Button.SetActive(false);
        UI_BotonAmarillo.SetActive(true);
        Auto_Button.SetActive(false);
        ModoAuto.Apagar_Automatico();
        flag2 = false;
    }


    public void CambiarAuto()
    {
        if (flag2 == false)
        {
            ModoAuto.CambiarRojo();
            Manual_Button.SetActive(false);
            UI_BotonAmarillo.SetActive(false);
            UI_BotonRojo.SetActive(false);
            UI_BotonVerde.SetActive(false);
            Auto_Button.SetActive(true);
            ModoAuto.Apagar_Automatico();
            ModoAuto.flag = false;
            flag2 = false;
        }
    }

}