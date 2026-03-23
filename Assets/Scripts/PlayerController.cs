using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public float speed;
    public Rigidbody2D rig;

    private Vector2 movementInput;
    private Vector2 jumpInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       rig.linearVelocity = new Vector2(movementInput.x * speed, rig.linearVelocity.y);
       //rig.linearVelocity = new Vector2(jumpInput.x, rig.linearVelocity.y * speed);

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

    

}
