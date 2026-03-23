using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rig;
    public float speed;
    public int damage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rig = GetComponent<Rigidbody2D>();

        Destroy(gameObject, 3f);
    }

    private void FixedUpdate()
    {
        rig.linearVelocity = Vector2.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            other.GetComponent<Enemy>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
