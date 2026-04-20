using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float fuerzaSalto = 7f;
    public float velocidad = 5f;
    private Rigidbody2D rb;
    private bool tocandoSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Si existe una posición guardada, el jugador aparece ahí
        if (PlayerPrefs.HasKey("CheckX"))
        {
            float x = PlayerPrefs.GetFloat("CheckX");
            float y = PlayerPrefs.GetFloat("CheckY");
            transform.position = new Vector3(x, y, transform.position.z);
        }
    }

    void Update()
    {
        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && tocandoSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            tocandoSuelo = false;
        }

        // Movimiento Horizontal
        float moverX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moverX * velocidad, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Suelo"))
        {
            tocandoSuelo = true;
        }
    }
}