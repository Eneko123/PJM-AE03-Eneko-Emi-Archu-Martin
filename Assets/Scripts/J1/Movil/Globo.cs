using UnityEngine;

public class Globo : MonoBehaviour
{
    public float speed = 3;
    private Vector2 direccion = new Vector2(-0.1f, 0.3f);
    public CreadorDeOleadas creadorDeOleadas;
    public Player player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        creadorDeOleadas = GameObject.Find("CreadorDeOleadas").GetComponent<CreadorDeOleadas>();
        player = GameObject.Find("Player").GetComponent<Player>();

    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.Translate(direccion * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PERDER"))
        {
            //perder
            Debug.Log("GAME OVER");
            player.Perder();
        }
        if (collision.gameObject.CompareTag("AGUJA"))
        {
            Debug.Log("Glovo PUM");
            creadorDeOleadas.EnemigoMuerto();
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

}
