using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise8 : MonoBehaviour
{
    [SerializeField] int voto;
    // Start is called before the first frame update
    void Start()
    {
        if (voto == 10)
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'A+'");
        }
        else if (voto == 9)
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'A'");
        }
        else if (voto == 8 && voto == 7)
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'B'");
        }
        else if (voto == 6)
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'C'");
        }
        else if (voto == 5)
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'D'");
        }
        else if (voto <= 4 )
        {
            Debug.Log("Il tuo voto con il sistema americano e' 'F'");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}