using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{   
    public static Player instance;

    public float moveSpeed = 5f;
    private bool canMove = false;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] SpriteRenderer sr;
    Animator animator;

    float x;
    float y;

    Vector2 movement;
    bool moving;
    void Awake()
    {
		instance = this;
        animator = GetComponent<Animator>();
    }

    
    void Start ()
    {
        EnableMovement();
    }

    void Update()
    {
        if (!canMove)
        {
            movement = Vector2.zero;
            UpdateAnimation();
            return;
        }

        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        movement = new Vector2(x, y);
        movement.Normalize();

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void UpdateAnimation()
    {
        if(movement.magnitude > 0.1f || movement.magnitude < -0.1f)
        {
            moving = true;
        }
        else
        {
            moving = false;
        }

        if(moving)
        {
            animator.SetFloat("MoveX", x);
            animator.SetFloat("MoveY", y);
        }

        animator.SetBool("Moving", moving);

        if (x > 0)
        {
            // face right
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else if (x < 0)
        {
            // face left
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    public void EnableMovement()
    {
        canMove = true;
    }

    public void DisableMovement()
    {
        canMove = false;
        movement = Vector2.zero;
    }

    public void FromBakeryPlayer()
    {
        moveSpeed = 4f;
        transform.localScale = new Vector3(0.16f, 0.16f, 0);
        transform.position = new Vector3(-0.93f, 9.19f,0);
    }

    public void FromMortaltoBakeryPlayer()
    {
        moveSpeed = 2f;
        transform.localScale = new Vector3(0.1f, 0.1f, 0);
        transform.position = new Vector3(-0.93f, 3.83f,0);
    }

    public void FromMortaltoElysiumPlayer()
    {
        moveSpeed = 2f;
        transform.localScale = new Vector3(0.1f, 0.1f, 0);
        transform.position = new Vector3(-16.65f, 9.94f,0);
    }

    public void FromElysiumtoMortalPlayer()
    {
        moveSpeed = 4f;
        transform.localScale = new Vector3(0.16f, 0.16f, 0);
        transform.position = new Vector3(-2.18f, 9.94f,0);
    }

}
