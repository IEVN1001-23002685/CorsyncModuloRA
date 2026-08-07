using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RutaVuelo : MonoBehaviour
{
    [Header("Ruta")]
    public Transform ruta;

    [Header("Movimiento")]
    public float velocidad = 1.5f;
    public float giro = 8f;
    public float distanciaCambio = 0.05f;

    private Transform[] puntos;
    private int puntoActual = 0;

    void Start()
    {
        // Obtener todos los hijos de la ruta
        puntos = new Transform[ruta.childCount];

        for (int i = 0; i < ruta.childCount; i++)
        {
            puntos[i] = ruta.GetChild(i);
        }

        // Colocar la luciérnaga en el primer punto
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
            puntoActual++;

            if (puntoActual >= puntos.Length)
                puntoActual = 0;
        }

        Vector3 direccion = (destino.position - transform.position).normalized;

        if (direccion != Vector3.zero)
        {
        Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion)*
        Quaternion.Euler(90f, 0f, 0f);


        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacionObjetivo,
            giro * Time.deltaTime);
        }
    }
}
