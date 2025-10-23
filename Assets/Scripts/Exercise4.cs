using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise4 : MonoBehaviour
{
    [SerializeField] int startingNumber;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Il numero selezionato e':" + startingNumber);
        Debug.Log("Il numero successivo e' :" + ++startingNumber);
        Debug.Log("Il numero successivo e' :" + ++startingNumber);
        Debug.Log("Il numero successivo e' :" + ++startingNumber);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
