using UnityEngine;

public class BulletMoveScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float moveSpeed = 10;
    public float deadZone = 8;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.right * moveSpeed) * Time.deltaTime;

        if (transform.position.x > deadZone || transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
