using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject Pipe;
    public GameObject NextPipe;
    public GameObject Bullet;
    
    public LogicScript Logic2;
    public BirdScript Bird2;
    public GameObject Shoot2;
    private float spawnRate = 1;
    private float timer = 0;
    private float heightOffSet = 10;
    
    

    void Start()
    {
        
        
        spawnPipe();
        


    }


    void Update()
    {
        
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else if (Bird2.birdisAlive && Logic2.playerScore <= 10)
        {
            spawnPipe();
            timer = 0;
        }
        else if (timer < spawnRate * 3)
        {
            
            timer += Time.deltaTime;
            
        }
        else if (Bird2.birdisAlive == true)
        {
            Shoot2.SetActive(true);
            spawnNextPipe();
            timer = 0;
        }
    }


    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffSet;
        float highestPoint = transform.position.y + heightOffSet;
        Instantiate(Pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
    void spawnNextPipe()
    {
        float lowestPoint = transform.position.y - 5;
        float highestPoint = transform.position.y - 5;
        Instantiate(NextPipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
    
    
    
}
