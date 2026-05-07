using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float velocidad = 5.0f, salto = 10f; // Speed of the object

    private float moviminento = 0f; // Movement variable

    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    [SerializeField] ParticleSystem particulas;

    private AudioSource efectoSonido;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool enSuelo = false; // Variable to check if the object is on the ground
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component attached to this GameObject
        efectoSonido = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        moviminento = Input.GetAxis("Horizontal"); // Get horizontal input (A/D or Left/Right arrows)
        rb.linearVelocity = new Vector2(moviminento * velocidad, rb.linearVelocity.y); // Set the velocity of the Rigidbody2D
        //Si pulsamos la tecla "W" o "Up Arrow", el objeto se moverá hacia arriba
        if (Input.GetKeyDown(KeyCode.UpArrow) && enSuelo)
        {
            rb.AddForce(new Vector2(0,salto), ForceMode2D.Impulse); // Apply an upward force to the Rigidbody2D
        }
    }

    void OnCollisionEnter2D(Collision2D objeto)
    {
        if (objeto.gameObject.tag == "Pelota")
        {
            var main = particulas.main; // Access the main module of the ParticleSystem

            main.startColor = objeto.gameObject.GetComponent<SpriteRenderer>().color; // Change the color of the particles to red

            particulas.Play(); // Play particle effect on collision with an enemy

            efectoSonido.Play();
        }

        if (objeto.gameObject.CompareTag("Suelo"))
        {
            enSuelo = true; // Set the flag to true when the object collides with the ground
        }
    }

    void OnCollisionExit2D(Collision2D objeto)
    {
        if (objeto.gameObject.CompareTag("Suelo"))
        {
            enSuelo = false; // Set the flag to false when the object exits collision with the ground
        }
    }
}
