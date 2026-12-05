using UnityEngine;

public class Hazard : MonoBehaviour
{
    public Transform hazardTarget;
    public GameObject thePlayer;

    void OnTriggerEnter(Collider other)
    {
        thePlayer.transform.position = hazardTarget.transform.position;
    }
}