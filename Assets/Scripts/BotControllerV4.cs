using UnityEngine;

public class BotControllerV4 : MonoBehaviour
{
    [SerializeField] Animator animator;
    private bool isWalking = false;
    private bool isIdle = true;
    private int IsWalking = Animator.StringToHash("isWalking");
    private int IsIdle = Animator.StringToHash("isIdle");
    [SerializeField] float moveSpeed = 2.5f;
    [SerializeField] float turnSpeed = 100f;
    private BotInputAction inputActions;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
        inputActions = new BotInputAction();
        inputActions.Enable();
    }

    private Vector2 GetInput()
    {
        Vector2 input = inputActions.BotCharActionMap.Move.ReadValue<Vector2>();
        //Vector2 input = Vector2.zero;
        //if (Input.GetKey(KeyCode.W)) input.y += 1;
        //if (Input.GetKey(KeyCode.S)) input.y -= 1;
        //if (Input.GetKey(KeyCode.A)) input.x -= 1;
        //if (Input.GetKey(KeyCode.D)) input.x += 1;

        isIdle = input == Vector2.zero;
        isWalking = !isIdle;

        return input;
    }

    private Vector2 GetInputNormalized()
    {
        return GetInput().normalized;
    }

    private void Animate()
    {
        animator.SetBool(IsWalking, isWalking);
        animator.SetBool(IsIdle, isIdle);
    }

    public void Move()
    {
        Vector3 direction = new Vector3(GetInputNormalized().x, 0, GetInputNormalized().y);        
        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.forward = Vector3.Slerp(transform.forward, direction, turnSpeed * Time.deltaTime);
    }

    public void Update()
    {
        Move();
        Animate();
    }
}
