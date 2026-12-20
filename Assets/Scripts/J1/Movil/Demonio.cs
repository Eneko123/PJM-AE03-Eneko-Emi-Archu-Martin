using UnityEngine;

public class Demonio : MonoBehaviour
{
    public float speed = 10;
    public Vector2 direccion;
    public Player player;
    public GameManager gm;
    public CreadorDeOleadas creadorDeOleadas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        creadorDeOleadas = GameObject.Find("CreadorDeOleadas").GetComponent<CreadorDeOleadas>();
        player = GameObject.Find("Player").GetComponent<Player>();

        direccion = (player.transform.position - transform.position).normalized;
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.Translate(direccion * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PERDER") ||
            collision.CompareTag("Player"))
        {
            Destroy(gameObject);
            Debug.Log("GAMEOVER");
            return;
        }

        // Solo el crucifijo puede eliminar al Demonio
        if (collision.CompareTag("CRUCIFIJO"))
        {
            creadorDeOleadas.EnemigoMuerto();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
