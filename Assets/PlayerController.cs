using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 1f;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 Movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {


        animator.SetFloat("Speed", Movement.sqrMagnitude);

    }

    void FixedUpdate()
    {
        float H = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(H * moveSpeed, rb.velocity.y);
        Movement = rb.velocity;
    }
}
