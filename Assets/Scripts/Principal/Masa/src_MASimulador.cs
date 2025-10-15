using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class src_MASimulador : MonoBehaviour
{
    public float amplitud = 2f;
    public float masa = 1f;
    public float k = 5f;
    public float fifi = 0f;
    
    private float omega;
    private float tiempo;
    private GameObject caja;
    
    void Start()
    {
        caja = GameObject.CreatePrimitive(PrimitiveType.Cube);
        caja.transform.parent = transform;
        caja.transform.localPosition = Vector3.zero;
        caja.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        
        var renderer = caja.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        
        omega = Mathf.Sqrt(k / masa);
        tiempo = 0f;
    }
    
    void Update()
    {
        tiempo += Time.deltaTime;
        float x = amplitud * Mathf.Cos(omega * tiempo + fifi);
        transform.position = new Vector3(x, transform.position.y, 0);
    }
    
    public void ActualizarMasita(float masaNueva)
    {
        masa = masaNueva;
        omega = Mathf.Sqrt(k / masa);
    }
}