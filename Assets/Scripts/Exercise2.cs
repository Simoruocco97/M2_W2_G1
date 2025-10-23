using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise2 : MonoBehaviour
{
    [SerializeField] int numeroIntero = 1;
    [SerializeField] int numeroFloat = 6;
    [SerializeField] int numeroDouble = 4;
    [SerializeField] int numeroShort = 3;

    // Start is called before the first frame update
    void Start()
    {      
        int somma = numeroIntero + numeroFloat + numeroDouble + numeroShort;
        int moltiplicazione = numeroIntero * numeroFloat * numeroDouble * numeroShort;
        int media = somma / 4;

        Debug.Log("La somma dei numeri e': " + somma);
        Debug.Log("La moltiplicazione dei numeri e': " + moltiplicazione);
        Debug.Log("La media dei numeri e': " + media);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
