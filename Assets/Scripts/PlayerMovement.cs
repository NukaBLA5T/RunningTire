using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    public float playerMovementSpeed;
    public float laneDistance = 2;
    public float laneSwitchSpeed = 10f;
    public float jumpForce = 8f;
    public float gravity = -20f;
    public bool groundCheck;
    public Animator animator;

    private int switchingLane;
    private float yVelocity;


    void Start()
    {
        controller = GetComponent<CharacterController>();

        switchingLane = 1;
        Vector3 pos = transform.position;
        pos.x = 0;
        transform.position = pos;
    }

    void Update()
    {
        if(!PlayerManager.isGameStarted)
            return;
        
        playerMovementSpeed += 0.1f * Time.deltaTime;     

        animator.SetBool("IsStarted", true);

        if (SwipeManager.swipeRight && switchingLane < 2)
        {
            switchingLane++;
        }

        if (SwipeManager.swipeLeft && switchingLane > 0)
        {
            switchingLane--;
        }

        if (SwipeManager.swipeUp     && controller.isGrounded)
        {
            Jump();
        }

        if (SwipeManager.swipeDown && controller.isGrounded)
        {
            StartCoroutine(Slide());
        }

        if (controller.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f;
            animator.SetBool("IsGrounded",true);
        }

        yVelocity += gravity * Time.deltaTime;
    }

    void FixedUpdate()
    {

        if(!PlayerManager.isGameStarted)
            return;

        groundCheck = controller.isGrounded;

        Vector3 move = Vector3.zero;

        move.z = playerMovementSpeed;

        float targetX = (switchingLane - 1) * laneDistance;
        float deltaX = targetX - transform.position.x;
        move.x = deltaX * laneSwitchSpeed;

        move.y = yVelocity;

        controller.Move(move * Time.fixedDeltaTime);
    }

    void Jump()
    {
        yVelocity = jumpForce;
        animator.SetBool("IsGrounded", false);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            PlayerManager.gameOver = true;
            SoundManager.Instance.PlaySound("Death");
            SoundManager.Instance.StopSound("MainTheme");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!animator.GetBool("IsSliding") && other.transform.tag == "ObstacleSlide")
        {
            PlayerManager.gameOver = true;     
            SoundManager.Instance.PlaySound("Death");
            SoundManager.Instance.StopSound("MainTheme");       
        }else if (other.transform.tag == "Coins")
        {
            SoundManager.Instance.PlaySound("Coin");
            Destroy(other.gameObject);
            PlayerManager.numberOfCoins ++;
        }
    }

    private IEnumerator Slide()
    {
        animator.SetBool("IsSliding",true);

        yield return new WaitForSeconds(1.2f);

        animator.SetBool("IsSliding",false);
    }
}