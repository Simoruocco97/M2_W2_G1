using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Hello World!"); // Il messaggio viene stampato una sola volta all'inizio del gioco
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Hello World!"); // Il messaggio viene stampato ad ogni frame, causando un flood di messaggi nella console
    }
}