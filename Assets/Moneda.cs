using UnityEngine;

public class Moneda : MonoBehaviour
{
    [SerializeField] private int valorMoneda = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica si lo que tocó la moneda tiene el Tag "Player"
        if (other.CompareTag("Player"))
        {
            
            ControladorDatos.instancia.SumarMonedas(valorMoneda);

            Debug.Log("¡Moneda recogida! +1");

            // Destruye la moneda de la escena
            Destroy(gameObject);
        }
    }
}