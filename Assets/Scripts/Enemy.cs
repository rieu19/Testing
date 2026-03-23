using UnityEngine;

public class Enemy : MonoBehaviour
{

    public int damage;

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
