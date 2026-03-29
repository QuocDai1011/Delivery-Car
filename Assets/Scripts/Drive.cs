using System;
using DefaultNamespace;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Drive : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float rotateSpeed = 200f;
    public AudioSource carSound;

    public float minX = -17f;
    public float maxX = 17f;
    public float minY = -12.7f;
    public float maxY = 13.5f;
    float vertical;
    float horizontal;


    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.WakeUp();
    }

    void Update()
    {
        if (Player.m_gameState != GameState.Playing) return;

        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        if (Player.m_gameState != GameState.Playing)
        {
            if (carSound.isPlaying)
                carSound.Stop();
            return;
        }

        bool isMoving = (vertical != 0 || horizontal != 0);

        // Bật tiếng khi bắt đầu di chuyển
        if (isMoving)
        {
            if (!carSound.isPlaying)
                carSound.Play();
        }
        else
        {
            if (carSound.isPlaying)
                carSound.Stop();
        }

        rb.MoveRotation(rb.rotation - horizontal * rotateSpeed * Time.fixedDeltaTime);

        Vector2 newPos = rb.position +
                         (Vector2)transform.up * (vertical * moveSpeed * Time.fixedDeltaTime);

        newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
        newPos.y = Mathf.Clamp(newPos.y, minY, maxY);

        rb.MovePosition(newPos);
    }
}