using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEditor.SceneManagement;

public class Coins : MonoBehaviour
{
    public AudioClip pickupSound;
    public void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        player.CollectCoins();
        Destroy(gameObject);
    }
}
