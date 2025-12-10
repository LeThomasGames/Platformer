using UnityEngine;

public class Mouvement : MonoBehaviour
{
    // Mouvement 
    public Rigidbody2D rb;
    public float mouvementSpeed;
    public float move;

    // Saut
    public float jumpForce;
    public GameObject groundcheck;
    public int totalAirJump = 1;
    public int amountAirJumpLeft;
        //Ground Check   
        private bool isGrounded = true;
        public float groundCheckX;
        public float groundCheckY;
        public LayerMask ground;

    // animation 
    public Animator anim;


    //Flip
    private int facingDirection = 1;
    public SpriteRenderer sp;


    void Update()
    {
        Flip();
        Animation();
        Environment();
        Inputs();
    }

    private void Inputs()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
            Jump();
        Move();
    }
    private void Environment()
    {
        isGrounded = Physics2D.OverlapBox(groundcheck.transform.position, new Vector2(groundCheckX, groundCheckY), 0f,ground);
    }
    private void Move()
    {
        move = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(mouvementSpeed * move, rb.velocity.y);
    }

    private void Flip()
    {
        if (move < 0)
        {
            facingDirection = -1;
        }
        else if (move > 0)
        {
            facingDirection = 1;
        }

        if (facingDirection == 1)
        {
            sp.flipX = false;
        }
        else if(facingDirection == -1)
        {
            sp.flipX = true;
        }
    }

    private void Jump()
    {
        if(isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            amountAirJumpLeft = totalAirJump;
        }
        else if(amountAirJumpLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            amountAirJumpLeft--;
        }
    }

    private void Animation()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(groundcheck.transform.position, new Vector3(groundCheckX, groundCheckY, 0.0f));
    }
}

