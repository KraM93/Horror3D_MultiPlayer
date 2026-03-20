using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode; 


public class PlayerInteractive : NetworkBehaviour
{
    

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Screamer") && IsOwner)
        {
            ScreamerTrigger trigger = other.GetComponent<ScreamerTrigger>();

            
            if (trigger != null)
            {
                StartCoroutine(trigger.ActivateScreamer());
            }
        }
    }
}