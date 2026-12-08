using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))] //This protects the GetComponent call in Awake from returning null.
public class SwanController : MonoBehaviour
{

    public enum State { Running, Flying, Landed, Crashed } //makes it easier to work with the character if its a enum state since the game is almost like a animation. 

    [Header("Running")]
    [SerializeField] float runSpeed = 6f;
    [SerializeField] bool autoLaunch = false;
    [SerializeField] float runTimeBeforeLaunch = 2f;

    float runTimer;

    [Header("Launch")]
    [SerializeField] float forwardSpeed = 6f;
    [SerializeField] float launchUpSpeed = 10f;
    [SerializeField] float gravityScale = 2f;

    [Header("Flap")]
    [SerializeField] float flapUpSpeed = 10f;       // vertical speed a flap sets
    [SerializeField] float flapForwardBoost = 2f;   // extra forward speed a flap adds
    [SerializeField] float boostDecay = 4f;         // how fast the boost fades (units/sec)

    [SerializeField] Transform visual;
    public State CurrentState { get; private set; } = State.Running; //set the state

    Rigidbody2D rb; //rigidbody is the rigidybody, duh
    float currentForwardSpeed;

    void Awake() //beore loading
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentState == State.Running)
        {
            if (CurrentState == State.Running)
            {
                runTimer += Time.deltaTime;

                if (autoLaunch && runTimer >= runTimeBeforeLaunch)
                    launch();
            }
        }

        if (CurrentState == State.Flying && visual != null)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, currentForwardSpeed) * Mathf.Rad2Deg;
            visual.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }

    bool LaunchPressed()
    {
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame); //was left click pressed basically? 
    }

    public void launch()
    {
        if (CurrentState != State.Running) return;

        currentForwardSpeed = forwardSpeed;
        CurrentState = State.Flying;
        rb.linearVelocity = new Vector2(forwardSpeed, launchUpSpeed);
    }

    void FixedUpdate()
    {
        if (CurrentState == State.Running)
        {
            rb.linearVelocity = new Vector2(runSpeed, rb.linearVelocity.y);
            return;
        }

        if (CurrentState != State.Flying) return; //if the swan isnt flying dont add fly force

        currentForwardSpeed = Mathf.MoveTowards(currentForwardSpeed, forwardSpeed, boostDecay * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector2(currentForwardSpeed, rb.linearVelocity.y);
    }

    public void Flap()
    {
        if (CurrentState != State.Flying) return;

        currentForwardSpeed = forwardSpeed + flapForwardBoost;
        rb.linearVelocity = new Vector2(currentForwardSpeed, flapUpSpeed);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (CurrentState == State.Flying && col.gameObject.CompareTag("Ground"))
        {
            CurrentState = State.Crashed;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
