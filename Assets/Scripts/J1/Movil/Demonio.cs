using UnityEngine;

public class Demonio : MonoBehaviour
{
    public float speed = 10;
    public Vector2 direccion;
    public Player player;
    public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        direccion = (player.transform.position - transform.position).normalized;
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.Translate(direccion * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PERDER") || (collision.gameObject.CompareTag("Player")))
        {
            Destroy(this.gameObject);
            //perder
            Debug.Log("GAMEOVER");
        }
        if (collision.gameObject.CompareTag("CRUCIFIJO"))
        {
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }   
    }

}
