using UnityEngine;
using UnityEngine.SceneManagement; //Para cambiar de nivel

public class ControladorMenu : MonoBehaviour
{
    // Cargar nivel del juego
    public void Jugar()
    {
       
        SceneManager.LoadScene("Escena1");
    }

    // Método que cerrará el ejecutable
    public void Salir()
    {
        Application.Quit();
        Debug.Log("Has salido del juego");
    }
}
