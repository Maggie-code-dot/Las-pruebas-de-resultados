using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si el objeto que entra al trigger es el Player
        if (collision.CompareTag("Player"))
        {
            // Guardamos la posición X e Y del checkpoint
            PlayerPrefs.SetFloat("CheckX", transform.position.x);
            PlayerPrefs.SetFloat("CheckY", transform.position.y);

            Debug.Log("Checkpoint guardado en: " + transform.position);
        }
    }
}