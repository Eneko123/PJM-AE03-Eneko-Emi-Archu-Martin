using UnityEngine;

public class Globo : MonoBehaviour
{
    public float speed = 10;
    private Vector2 direccion = new Vector2(-0.1f, 0.3f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        }
        if (collision.gameObject.CompareTag("AGUJA"))
        {
            Debug.Log("Glovo PUM");
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

}
