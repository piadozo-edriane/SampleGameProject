using UnityEngine;
public class EnemyRespawner : MonoBehaviour
{
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private GameObject enemyPreFab;
    [SerializeField] private Transform[] respawnPoints;
    [Space]
    [SerializeField] private float initialCooldown = 2f;
    [SerializeField] private float coolDownDecresedRate = .05f;
    [SerializeField] private float coolDownCap = .7f;
    private float timer;
    private Transform player;
    private void Awake()
    {
        player = GameObject.FindFirstObjectByType<Entity>()?.transform;
        timer = initialCooldown;
        cooldown = initialCooldown;
    }
    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = cooldown;
            CreateNewEnemy();
            cooldown = Mathf.Max(coolDownCap, cooldown - coolDownDecresedRate);
        }
    }
    private void CreateNewEnemy()
    {
        if (player == null) return;
        int respawnIndex = Random.Range(0, respawnPoints.Length);
        Vector3 spawnPoint = respawnPoints[respawnIndex].position;
        GameObject newEnemy = Instantiate(enemyPreFab, spawnPoint, Quaternion.identity);
        bool createdOnTheRight = spawnPoint.x > player.position.x;
        Entity enemyEntity = newEnemy.GetComponent<Entity>();
        if (enemyEntity != null && createdOnTheRight && enemyEntity.facingRight)
        {
            enemyEntity.Flip();
        }
    }
}