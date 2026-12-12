using UnityEngine;

public class Globo : MonoBehaviour
{
    public float speed = 10;
    public Vector2 direccion = new Vector2(-1, 0.3f);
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
        }
        if (collision.gameObject.CompareTag("AGUJA"))
        {
            //perder
            Debug.Log("GAMEOVER");
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

}
