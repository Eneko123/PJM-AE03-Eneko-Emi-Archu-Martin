using UnityEngine;

public class Rueda : MonoBehaviour
{
    public float speed = 10;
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
        this.gameObject.transform.Translate(Vector3.left * speed * Time.deltaTime);
        this.gameObject.transform.GetChild(0).Rotate(Vector3.forward * speed * Time.deltaTime * 20);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PERDER"))
        {
            //perder
            Debug.Log("GAMEOVER");
            player.Perder();
        }
        if (collision.gameObject.CompareTag("pinchoTornillo"))
        {
            //perder
            creadorDeOleadas.EnemigoMuerto();
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

}
