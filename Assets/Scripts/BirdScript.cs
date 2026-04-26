using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public GameObject Bullet;
    public BirdScript Bird2;
    public Rigidbody2D myRigidBody;
    public float flapStrength;
    public LogicScript logic;


    public bool birdisAlive = true;

    void Start()
    {
        logic = GameObject.Find("LogicManager").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space) && birdisAlive)
        //{
        //    myRigidBody.linearVelocity = Vector2.up * flapStrength;
        //}
        //if (Input.GetKeyDown(KeyCode.P) && birdisAlive)
        //{
        //    ShootBullet();


        //}


        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame &&
            birdisAlive== true)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
        }
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            birdisAlive ==true)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
        }
        if (transform.position.y > 34 || transform.position.y < -11)
        {
            if (!birdisAlive)
            {
                return;
            }
            logic.GameOver();
            birdisAlive = false;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        birdisAlive = false;
    }

    public void ShootBullet()
    {
        Instantiate(Bullet, new Vector3(-10, Bird2.transform.position.y, 0), transform.rotation);

    }
}

public class ScreenBoundaryChecker : MonoBehaviour
{
    public bool birdisAlive = true;
    public LogicScript logic;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }
    void Update()
    {

        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        if (viewPos.y < 0)
        {
            if (!birdisAlive)
            {
                return;
            }
            logic.GameOver();
            birdisAlive = false;
        }
        else if (viewPos.y > 1)
        {
            if (!birdisAlive)
            {
                return;
            }
            logic.GameOver();
            birdisAlive  = false;
        }

    }
}