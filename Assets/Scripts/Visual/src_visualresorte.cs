using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class src_visualresorte : MonoBehaviour
{
    public Transform puntofijo;
    public Transform masita;
    private LineRenderer resortevisual;

    [Range(0.01f, 0.2f)] public float amplitud = 0.05f;  // grosor de la onda
    [Range(5, 100)] public int vueltas = 25;             // cantidad de rizos del resorte
    [Range(20, 200)] public int segmentos = 100;          // suavidad visual

    void Start()
    {
        // Crear objeto con LineRenderer
        GameObject lineaObj = new GameObject("ResorteVisual");
        lineaObj.transform.parent = transform;

        resortevisual = lineaObj.AddComponent<LineRenderer>();

        // Configurar material metálico suave
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(0.75f, 0.75f, 0.75f, 1f); // gris metálico
        resortevisual.material = mat;

        // Ancho de línea
        resortevisual.startWidth = 0.05f;
        resortevisual.endWidth = 0.05f;

        // Antialias y alineación
        resortevisual.textureMode = LineTextureMode.Stretch;
        resortevisual.alignment = LineAlignment.TransformZ;

        // Activar suavizado si está disponible
        QualitySettings.antiAliasing = 4;

        // Gradiente metálico (gris claro a gris oscuro)
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.8f, 0.8f, 0.8f), 0.0f),
                new GradientColorKey(new Color(0.6f, 0.6f, 0.6f), 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            }
        );
        resortevisual.colorGradient = grad;
    }

    void Update()
    {
        resortevisual.positionCount = segmentos;

        Vector3 start = puntofijo.position;
        Vector3 end = masita.position;
        Vector3 direction = (end - start).normalized;
        float longitud = Vector3.Distance(start, end);

        // Vector perpendicular para crear la oscilación
        Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward).normalized;

        for (int i = 0; i < segmentos; i++)
        {
            float t = (float)i / (segmentos - 1);
            Vector3 pos = Vector3.Lerp(start, end, t);

            // Oscilación tipo resorte
            pos += perpendicular * Mathf.Sin(t * Mathf.PI * vueltas) * amplitud;

            resortevisual.SetPosition(i, pos);
        }
    }
}