using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private GameObject bomb;
    private GameManager gameManager;
    private Collider bombCollider;

    private void Start()
    {
        bombCollider = GetComponent<Collider>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bomb.SetActive(false);
            bombCollider.enabled = false;
            gameManager.lifes --;
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
    }
}