using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))] //This protects the GetComponent call in Awake from returning null.
public class SwanController : MonoBehaviour
{

    public enum State { Ready, Flying, Landed, Crashed } //makes it easier to work with the character if its a enum state since the game is almost like a animation. 

    [Header("Launch")]
    [SerializeField] float forwardSpeed = 6f;
    [SerializeField] float launchUpSpeed = 10f;

    public State CurrentState { get; private set; } = State.Ready; //set the state

    Rigidbody2D rb; //rigidbody is the rigidybody, duh

    void Awake() //beore loading
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentState == State.Ready && LaunchPressed())
        {
            launch(); //does the launch if launch was pressed and if the currentstate is ready
        }
    }

    bool LaunchPressed()
    {
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame); //was left click pressed basically? 
    }

    void launch()
    {
        CurrentState = State.Flying;
        rb.gravityScale = 2f;
        rb.linearVelocity = new Vector2(forwardSpeed, launchUpSpeed);
    }

    void FixedUpdate()
    {
        if (CurrentState != State.Flying) return; //if the swan isnt flying dont add fly force

        rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y); //if it is add fly force
    }

    public void Flap(float strength)
    {
        if (CurrentState == State.Flying)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, strength);
        }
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
