using UnityEngine;

public class Rueda : MonoBehaviour
{
    public float speed = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PERDER"))
        {
            //perder
        }
        if (collision.gameObject.CompareTag("pinchoTornillo"))
        {
            //perder
            Debug.Log("GAMEOVER");
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }

}
