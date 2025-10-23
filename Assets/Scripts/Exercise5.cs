using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SerializeField] class Exercise5 : MonoBehaviour
{
    [SerializeField] int startingNumber;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Il numero selezionato e':" + startingNumber);
        Debug.Log("Il numero precedente e' :" + --startingNumber);
        Debug.Log("Il numero precedente e' :" + --startingNumber);
        Debug.Log("Il numero precedente e' :" + --startingNumber);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}