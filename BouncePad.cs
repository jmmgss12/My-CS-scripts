using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BouncePad : MonoBehaviour
{
    public float jumpForce = 15f;

    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<Rigidbody>()?.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnTriggerExit(Collider other)
    {

    }
}
