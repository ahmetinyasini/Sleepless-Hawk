using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public BirdScript birdScript;
    private float moveSpeed = 15;
    public float deadZone = -60;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        birdScript = GameObject.FindGameObjectWithTag("Player").GetComponent<BirdScript>();
    }

    
    void Update()
    {
        if(birdScript.birdisAlive == true)
        {
            transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
        }
            

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
        
    }
}
