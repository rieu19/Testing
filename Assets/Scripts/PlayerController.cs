using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public float speed;
    public Rigidbody2D rig;

    private Vector2 movementInput;
    private Vector2 jumpInput;

    public Transform firePoint;
    public GameObject bulletPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame

    private void FixedUpdate()
    {
        rig.linearVelocity = new Vector2(movementInput.x * speed, rig.linearVelocity.y);
    }

    void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("PULOU!!!");
          //  jumpInput = value.Get<Vector2>();
        }
    }

    void OnPause(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("PAUSEI O JOGO");
        }
    }

    void OnCrouch(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("AGACHOU BB");
        }
    }

    void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

}
