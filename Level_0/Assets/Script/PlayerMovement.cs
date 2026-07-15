using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Animator animator;
    bool gamePaused = false;
    private float Movement;
    [SerializeField] float Speed=5f;
    [SerializeField] float jumpHight = 3f;
    [SerializeField] Rigidbody2D rb;
    public bool isGround=true;
    private bool faceingRight = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       Movement=Input.GetAxisRaw("Horizontal");
        if (Movement < 0f && faceingRight)  { 
            transform.eulerAngles=new Vector3(0f, -180f, 0f);
            faceingRight=false;
        }
        else if (Movement > 0f && !faceingRight) {
            transform.eulerAngles=new Vector3(0f, 0f, 0f);
            faceingRight=true;
        }
        if (Input.GetKey(KeyCode.Space) && isGround )
        {
            jump();
            isGround=false;
            animator.SetBool("Jump", true);

        }
        if (Mathf.Abs(Movement) >.1f)
        {
            animator.SetFloat("Run",1f);
                }
        else if (Movement < .1f)
        {
            animator.SetFloat("Run", 0f);
        }
        PauseGame();
       
    }
    void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gamePaused = !gamePaused;
        }
        if (gamePaused)
        {
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }
        else if(!gamePaused)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
    private void FixedUpdate()
    {
        transform.position +=new Vector3(Movement * Time.fixedDeltaTime * Speed, 0f,0f);
    }
    void jump()
    {
        rb.AddForce(new Vector2(0f,jumpHight ), ForceMode2D.Impulse);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }
    }
}
