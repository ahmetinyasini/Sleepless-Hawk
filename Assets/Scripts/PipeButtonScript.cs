using UnityEngine;

public class PipeButtonScript : MonoBehaviour
{
    
    public NextPipeMoveScript NextPipeMoveScript;
    
    void Start()
    {
        NextPipeMoveScript = gameObject.GetComponentInParent<NextPipeMoveScript>();
    }

    
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        
        if (collision.gameObject.layer == 6)
        {
            NextPipeMoveScript.MoveMiddleUp();
            Destroy(gameObject);
        }

    }
}
