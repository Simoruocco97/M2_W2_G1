using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise3 : MonoBehaviour
{
    [SerializeField] int verificatore;

    // Start is called before the first frame update
    void Start()
    {
        if (verificatore % 2 == 0)
        {
            Debug.Log("Il numero e' pari");
        }
        else
        {
            Debug.Log("Il numero e' dispari");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}