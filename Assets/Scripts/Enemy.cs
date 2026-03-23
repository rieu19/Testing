using UnityEngine;

public class Enemy : MonoBehaviour
{

    public int damage;
    public float speed;
    public int health;


    private void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        if(transform.position.x < -13f)
        {
            Destroy(gameObject);
        }
    }


    //private void OnCollisionEnter2D(Collision2D obj)
    //{
    //    if(obj.gameObject.tag == "Player")
    //    {
    //        Debug.Log("Encostou");
    //    }
    //}

    private void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.gameObject.tag == "Player")
        {
            obj.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }


    //private void OnCollisionExit2D(Collision2D obj)
    //{
    //    if(obj.gameObject.tag == "Player")
    //    {
    //        Debug.Log("SAIU");
    //    }
    //}

    //private void OnCollisionStay2D(Collision2D obj)
    //{
    //    if(obj.gameObject.tag == "Player")
    //    {
    //        Debug.Log("TOCANDO!");
    //    }
    //}

    //private void OnTriggerExit2D(Collider2D obj)
    //{
    //    if(obj.gameObject.tag == "Player")
    //    {
    //        Debug.Log("SAIU");
    //    }
    //}

    //private void OnTriggerStay2D(Collider2D obj)
    //{
    //    if (obj.gameObject.tag == "Player")
    //    {
    //        Debug.Log("TOCANDO");
    //    }
    //}

}
