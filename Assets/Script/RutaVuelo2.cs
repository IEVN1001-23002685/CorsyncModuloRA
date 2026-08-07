using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RutaVuelo2 : MonoBehaviour
{
    [Header("Ruta")]
    public Transform ruta;

    [Header("Movimiento")]
    public float velocidad = 0.6f;
    public float distanciaCambio = 0.05f;

    private Transform[] puntos;
    private int puntoActual = 0;
    private bool regresando = false;

    void Start()
    {
        puntos = new Transform[ruta.childCount];

        for (int i = 0; i < ruta.childCount; i++)
            puntos[i] = ruta.GetChild(i);

        transform.position = puntos[0].position;
    }

    void Update()
    {
        if (puntos.Length == 0)
            return;

        Transform destino = puntos[puntoActual];

        transform.position = Vector3.MoveTowards(
            transform.position,
            destino.position,
            velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino.position) < distanciaCambio)
        {
            if (!regresando)
            {
                puntoActual++;

                if (puntoActual >= puntos.Length - 1)
                    regresando = true;
            }
            else
            {
                puntoActual--;

                if (puntoActual <= 0)
                    regresando = false;
            }
        }
    }
}
