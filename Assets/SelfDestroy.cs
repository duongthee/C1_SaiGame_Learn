using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    void Start()
    {
        Invoke ("Destroy" , 12f);
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(gameObject);
        
    }
}
