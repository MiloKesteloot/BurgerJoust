using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Spawns ingredients at the left or right edge of the screen and sends them
// flying horizontally across it.
public class BurgerRain : MonoBehaviour
{
    [SerializeField] public List<GameObject> burgersIngredients;

    [Tooltip("Seconds between spawns at 100% spawn rate (round 2). Scaled by round.")]
    [SerializeField] private float spawnInterval = 1.6f;
    [Tooltip("Distance from center (x) where food spawns, just off screen.")]
    [SerializeField] private float spawnX = 10f;
    [Tooltip("Lowest and highest spawn height (world y).")]
    [SerializeField] private Vector2 spawnHeightRange = new Vector2(-4f, -0.5f);
    [Tooltip("Min and max horizontal speed.")]
    [SerializeField] private Vector2 speedRange = new Vector2(3f, 6f);
    [Tooltip("Food travels at a random angle up to this many degrees above or below horizontal.")]
    [SerializeField] private float maxLaunchAngle = 10f;
    [Tooltip("Spawn weight for ingredients the current order still needs (others are 1).")]
    [SerializeField] private float neededWeight = 1.5f;

    void Start()
    {
        StartCoroutine(IngredientSpawn());
    }

    // Weighted random pick: ingredients the current order still needs are more likely.
    private GameObject PickIngredient()
    {
        float total = 0f;
        float[] weights = new float[burgersIngredients.Count];
        for (int i = 0; i < burgersIngredients.Count; i++)
        {
            weights[i] = IsNeeded(burgersIngredients[i]) ? neededWeight : 1f;
            total += weights[i];
        }

        float roll = Random.value * total;
        for (int i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0f) return burgersIngredients[i];
        }
        return burgersIngredients[burgersIngredients.Count - 1];
    }

    private static bool IsNeeded(GameObject prefab)
    {
        if (OrderManager.Instance == null || prefab == null) return false;
        SpriteRenderer sr = prefab.GetComponentInChildren<SpriteRenderer>();
        return sr != null && OrderManager.Instance.IsStillNeeded(sr.sprite);
    }

    public IEnumerator IngredientSpawn()
    {
        while (true)
        {
            SpawnBurger();
            int round = OrderManager.Instance != null ? OrderManager.Instance.Round : 1;
            yield return new WaitForSeconds(spawnInterval / SpawnRateMultiplier(round));
        }
    }

    // Round 1: 50%, then each round multiplies the rate by 1 + 1/2^(round-2):
    // x2 -> 100%, x1.5 -> 150%, x1.25 -> 187.5%, x1.125 -> ~211%, ... (levels off near 238%).
    public static float SpawnRateMultiplier(int round)
    {
        float rate = 0.5f;
        for (int k = 0; k < round - 1; k++)
        {
            rate *= 1f + 1f / (1 << Mathf.Min(k, 30));
        }
        return rate;
    }

    public void SpawnBurger()
    {
        GameObject prefab = PickIngredient();

        bool fromLeft = Random.value < 0.5f;
        float x = fromLeft ? -spawnX : spawnX;
        float y = Random.Range(spawnHeightRange.x, spawnHeightRange.y);
        Vector3 spawnPosition = new Vector3(x, y, transform.position.z);

        GameObject food = Instantiate(prefab, spawnPosition, Quaternion.identity);

        float speed = Random.Range(speedRange.x, speedRange.y);
        float angle = Random.Range(-maxLaunchAngle, maxLaunchAngle) * Mathf.Deg2Rad;
        Vector2 velocity = new Vector2((fromLeft ? 1f : -1f) * Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        if (food.TryGetComponent(out DestroyBurger mover)) mover.Launch(velocity);
    }
}
