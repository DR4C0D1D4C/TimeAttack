using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject timer;
    [SerializeField] private GameObject gameOver;

    [Header("Movimiento")]
    [SerializeField] private float movementForce = 7.0f;
    [SerializeField] private float jumpForce = 7.0f;

    [Header("Tiempo")]
    [SerializeField] private float startingTime = 20.0f;
    [SerializeField] private float pickUpExtraTime = 5.0f; //El tiempo en segundos que recuperas al coger un objeto

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private SpriteRenderer sr;

    private Vector2 movementInput;
    private bool isGrounded;

    private bool isGameOver;
    private float timeRemaining;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        sr = GetComponent<SpriteRenderer>();

        Physics2D.queriesStartInColliders = false;

        isGrounded = false;
        isGameOver = false;

        timeRemaining = startingTime;

        timer.SetActive(true);
        gameOver.SetActive(false);
    }

    void Update()
    {
        if (!isGameOver)
        {
            timeManagement();

            movementInput = playerInput.actions["Move"].ReadValue<Vector2>();

            if (movementInput.x != 0f)
            {
                if (movementInput.x > 0f)
                {
                    sr.flipX = false;
                }
                else
                {
                    sr.flipX = true;
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isGameOver)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);

            if (hit.collider != null && hit.distance < 0.6f && rb.linearVelocityY < 0.01f)
            {
                isGrounded = true;
            }

            rb.AddForce(Vector2.right * movementInput.x * movementForce);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded && !isGameOver)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    private void timeManagement()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
        else if (timeRemaining <= 0.0f)
        {
            timeRemaining = 0;
            Time.timeScale = 0;
            isGameOver = true;
            gameOver.GetComponent<TMP_Text>().text = "game over";
            gameOver.SetActive(true);
        }

        int min = Mathf.FloorToInt(timeRemaining / 60);
        int sec = Mathf.FloorToInt(timeRemaining % 60);
        timer.GetComponent<TMP_Text>().text = string.Format("{0:00}:{1:00}", min, sec);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Gem")
        {
            timeRemaining += pickUpExtraTime;
            Destroy(collision.gameObject);
        }

        if (collision.tag == "Finish")
        {
            isGameOver = true;
            gameOver.GetComponent<TMP_Text>().text = "victory";
            gameOver.SetActive(true);
            Time.timeScale = 0;
        }

        if (collision.tag == "Border")
        {
            timeRemaining = 0;
            timeManagement();
        }
    }
}
