using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Exercise7 : MonoBehaviour
{
    [SerializeField] int variabile1;
    [SerializeField] int variabile2;
    // Start is called before the first frame update
    void Start()
    {
        if (variabile1 == variabile2)
        {
            Debug.Log("Le variabili sono uguali");
        }
        else if (variabile1 > variabile2)
        {
            Debug.Log("La variabile2 '" + variabile2 + "' e' minore della variabile1");
        }
        else
        {
            Debug.Log("La variabile1 '" + variabile1 + "' e' minore della variabile2");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}