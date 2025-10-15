using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; //llamar al componente de canvas

public class src_frecuencianormal : MonoBehaviour
{
   public src_MASimulador masimulador; //referencia al script que tiene masa y k
   public TextMeshProUGUI txtfrecuencia;
   
   private float tiempo;

    void Update()
    {
        tiempo += Time.deltaTime;
        
        //colocar la fórmula de la frecuencia :)
        float omega = Mathf.Sqrt(masimulador.k / masimulador.masa);
        float frecuencia = omega / (2f * Mathf.PI);
        
        // Calcular posición y velocidad
        float x = masimulador.amplitud * Mathf.Cos(omega * tiempo + masimulador.fifi);
        float velocidad = -masimulador.amplitud * omega * Mathf.Sin(omega * tiempo + masimulador.fifi);

        //orientado a texto
        txtfrecuencia.text = "Frecuencia = " + frecuencia.ToString("F2") + "Hz\n" +
                             "Velocidad: " + velocidad.ToString("F2") + " m/s\n" +
                             "Posición: " + x.ToString("F2") + " m";
    }
}