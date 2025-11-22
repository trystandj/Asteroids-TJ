using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject asteroidPrefab; 
    public int spawnAmount = 1;
    public float spawnRate = 1f;
    public float spawnRadius = 10f;
    public float size = 1f;
    public float trajectoryVariance = 15f;

    private void Start()
    {
        InvokeRepeating("SpawnAsteroid", 0f, spawnRate);
    }

    private void SpawnAsteroid()
    {
        for (int i = 0; i < spawnAmount; i++)
        {
            
            Vector3 spawnDirection = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 spawnPoint = transform.position + spawnDirection;

            float variance = Random.Range(-trajectoryVariance, trajectoryVariance);
            Quaternion spawnRotation = Quaternion.AngleAxis(variance, Vector3.forward);

            GameObject obj = Instantiate(asteroidPrefab, spawnPoint, spawnRotation);
            Asteroid asteroid = obj.GetComponent<Asteroid>();

            asteroid.size = size;

            Vector2 trajectory = spawnRotation * -spawnDirection;
            asteroid.SetTrajectory(trajectory);
            asteroid.gameManager = gameManager;
        }
    }
}
