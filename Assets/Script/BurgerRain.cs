using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Spawns ingredients at the left or right edge of the screen and sends them
// flying horizontally across it.
public class BurgerRain : MonoBehaviour
{
    [SerializeField] public List<GameObject> burgersIngredients;

    [SerializeField] private float spawnInterval = 0.8f;
    [Tooltip("Distance from center (x) where food spawns, just off screen.")]
    [SerializeField] private float spawnX = 10f;
    [Tooltip("Lowest and highest spawn height (world y).")]
    [SerializeField] private Vector2 spawnHeightRange = new Vector2(-4f, -0.5f);
    [Tooltip("Min and max horizontal speed.")]
    [SerializeField] private Vector2 speedRange = new Vector2(3f, 6f);

    void Start()
    {
        StartCoroutine(IngredientSpawn());
    }

    public IEnumerator IngredientSpawn()
    {
        while (true)
        {
            SpawnBurger();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void SpawnBurger()
    {
        GameObject prefab = burgersIngredients[Random.Range(0, burgersIngredients.Count)];

        bool fromLeft = Random.value < 0.5f;
        float x = fromLeft ? -spawnX : spawnX;
        float y = Random.Range(spawnHeightRange.x, spawnHeightRange.y);
        Vector3 spawnPosition = new Vector3(x, y, transform.position.z);

        GameObject food = Instantiate(prefab, spawnPosition, Quaternion.identity);

        float speed = Random.Range(speedRange.x, speedRange.y);
        Vector2 velocity = new Vector2(fromLeft ? speed : -speed, 0f);
        if (food.TryGetComponent(out DestroyBurger mover)) mover.Launch(velocity);
    }
}
