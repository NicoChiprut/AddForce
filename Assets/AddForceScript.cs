using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddForceScript : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float jumpforce;
    [SerializeField] Transform directionTR;



    private void OnMouseDown()
    {
        Jump();
    }
    private void Jump()
    {
        rb.AddForce(directionTR.forward* jumpforce, ForceMode.Impulse);
    }
}
