using UnityEngine;
using TMPro;
using Firebase.Firestore; 
using Firebase.Extensions; 
using System.Collections.Generic;

public class ControladorDatos : MonoBehaviour
{
    // Esta variable permite que otros scripts accedan aquí fácilmente
    public static ControladorDatos instancia;

    [Header("Variables de Progreso")]
    public int monedasTotales = 0;

    [Header("Configuración de UI")]
    public TextMeshProUGUI textoMonedas;
    private FirebaseFirestore db;

    private void Awake()
    {
        // Configuración para que el GameManager sea único y persista entre niveles
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Si ya existe uno, destruye el nuevo para no duplicar datos
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Esto asegura que al iniciar el juego, el texto muestre el valor inicial
        ActualizarInterfaz();
    }

    // Función que llama la moneda al ser recolectada
    public void SumarMonedas(int cantidad)
    {
        monedasTotales += cantidad;
        Debug.Log("Monedas en total: " + monedasTotales);

        GuardarProgresoNube();
        ActualizarInterfaz();
    }
    
    public void GuardarProgresoNube()
    {
        db = FirebaseFirestore.DefaultInstance; // Inicializa si no lo has hecho
        DocumentReference docRef = db.Collection("progreso_jugadores").Document("jugador_unico");

        Dictionary<string, object> datos = new Dictionary<string, object>
        {
            { "monedas", monedasTotales }
        };

        docRef.SetAsync(datos).ContinueWithOnMainThread(task => {
            Debug.Log("¡Mensaje de prueba: Progreso guardado en Firebase!");
        });
    }

    // Función para actualizar el texto de la interfaz
    public void ActualizarInterfaz()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = "Monedas: " + monedasTotales;
        }
    }
}