using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireAnimation : MonoBehaviour
{
    public float speed = 0.08f;
    Material mat;
    Vector2 offset;
    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }
    void Update()
    {
        offset.y += speed * Time.deltaTime;
        mat.SetTextureOffset("_MainTex", offset);
    }
}
