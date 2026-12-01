using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    public int damage = 1;

    public Transform player;
    public float chaseSpeed = 2f;
    public LayerMask groundLayer;
    public bool isGapAhead;
    RaycastHit2D GapCheck;

    private Rigidbody2D rb;
    private bool isGrounded;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, groundLayer);

        float direction = Mathf.Sign(player.position.x - transform.position.x);

        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);

            RaycastHit2D groundInFront = Physics2D.Raycast(transform.position, new Vector2(direction, 0), 0f, groundLayer);
            GapCheck = Physics2D.Raycast(transform.position + new Vector3(direction * 0f, 0, 0), Vector2.down, groundLayer);
        }

        if (isGrounded && isGapAhead)
        {
            chaseSpeed = 0f;
        }
    }
}
