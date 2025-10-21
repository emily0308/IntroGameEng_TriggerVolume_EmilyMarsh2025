using UnityEngine;
using System.Collections;

public class TriggerScript : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("A collider has entered the TriggerScript trigger");
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("A collider is inside the TriggerScript trigger");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("A collider has exited the TriggerScript trigger");
    }
}
