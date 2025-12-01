using UnityEngine;
public class TutorialSpawner : MonoBehaviour
{
    public GameObject waterDropPrefab;
    public float spawnRadius = 0.25f;
    public float spawnInterval = 0.2f;
    float timer = 0f;

    void Start()
    {
        
    }

    void Update()
    {
        if (timer <= 0f)
        {
            // TODO: Write code here to set the timer to the spawn interval.
            // This is important so that water drops aren't being spawned every frame.
            //

            //

            var randomAngle = Random.Range(0, Mathf.PI * 2);
            var randomDifference = Random.Range(0, spawnRadius) * new Vector3(Mathf.Cos(randomAngle), 0, Mathf.Sin(randomAngle));
            var spawnPosition = transform.position + randomDifference;
            
            // TODO: Instantiate the water droplet using "waterDropPrefab" and "spawnPosition".
            // If rotation needs to be specified you can use Quaternion.identity
            //

            //
        }
        
        // TODO: Let's update the timer each frame. Decrement the timer by the global variable "Time.deltaTime".
        // 

        //
    }
}