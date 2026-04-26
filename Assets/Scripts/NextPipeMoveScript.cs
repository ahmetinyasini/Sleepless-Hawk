using UnityEngine;

public class NextPipeMoveScript : MonoBehaviour
{
    
    public BirdScript birdScript;
    private float moveSpeed = 10;
    private float deadZone = -60;
    
    void Start()
    {
        birdScript = GameObject.FindGameObjectWithTag("Player").GetComponent<BirdScript>();
    }


    void Update()
    {
        if (birdScript.birdisAlive == true)
        {
            transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
        }


        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    public void MoveMiddleUp()
    {
        Transform firstChild = transform.GetChild(1);
        Vector3 pos = firstChild.position;
        pos.y -= 1f;
        firstChild.position = pos;
        pos.y -= 1f;
        firstChild.position = pos;
        pos.y -= 1f;
        firstChild.position = pos;
        pos.y -= 1f;
        firstChild.position = pos;
        pos.y -= 1f;
        firstChild.position = pos;
        pos.y -= 1f;
        firstChild.position = pos;

        Transform secondChild = transform.GetChild(0);
        Vector3 pos2 = secondChild.position;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 1f;
        secondChild.position = pos2;
        pos2.y += 0.5f;
        secondChild.position = pos2;


    }
}
