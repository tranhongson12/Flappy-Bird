using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float Amplitude = 0.1f;
    [SerializeField] private float speed = 4f;

    [Header("Movement")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float rotationSpeed = 20f;

    private Rigidbody2D rb;
    private Vector3 startPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
      
    }

    void Start()
    {
        startPos = Vector3.zero;
        rb.simulated = false;
    }

    void Update()
    {
    

        if (GameManager.Instance.GameState == GameState.Home || GameManager.Instance.GameState == GameState.GetReady)
        {
            FloatIdle();
        }
        else
        {
            RotatePlayer();

        }
    }

    void FloatIdle()
    {
       float newY = startPos.y + Mathf.Sin(Time.time * speed) * Amplitude;
       transform.position = new Vector3(startPos.x, newY, startPos.z);


    }

    void RotatePlayer()
    {
        float angle = Mathf.Clamp(rb.linearVelocityY * 5f, -90f, 30f);
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 0f, angle), rotationSpeed * Time.deltaTime);
    }

    public void OnTap(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if(GameManager.Instance.GameState == GameState.Home || GameManager.Instance.GameState == GameState.GameOver) return;

        if (GameManager.Instance.GameState == GameState.GetReady)
        {
            GameManager.Instance.GamePlay();
            rb.simulated = true;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        AudioManager.Instance.Fly();

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance.GameState == GameState.GameOver) return;
        if(!collision.collider.CompareTag("Obstacle")) return;

        AudioManager.Instance.Hit();
        StartCoroutine(DieSound());


        GameManager.Instance.GameOver();

    }

    IEnumerator DieSound()
    {
        yield return new WaitForSeconds(0.3f);
        AudioManager.Instance.Die();
    }

    public void ResetPlayer()
    {
        rb.simulated = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        startPos = new Vector3(-0.5f, 0f,0f);
        transform.position = startPos;
        transform.rotation = Quaternion.identity;
    }

}
