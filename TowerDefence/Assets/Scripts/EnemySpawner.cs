using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("敵のプレハブ（3種類を登録）")]
    public GameObject[] enemyPrefabs;

    [Header("このSpawnerがスポーンさせる総数")]
    public int totalEnemiesToSpawn = 5;

    [Header("スポーンの間隔（秒）")]
    public float spawnInterval = 2f;

    // --- 修正：インスペクターで複数（配列）を綺麗に登録・管理できるようにする ---
    [Header("進む順番にEnemyrootオブジェクトを複数登録してください")]
    public Transform[] routeWaypoints;
    // ---------------------------------------------------------------------

    private int enemiesSpawnedCount = 0;
    private float timer = 0f;
    private bool isFinishedReported = false;

    void Start()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("Enemy Prefabs が登録されていません！");
            enabled = false;
            return;
        }

        if (routeWaypoints == null || routeWaypoints.Length == 0)
        {
            Debug.LogError($"{gameObject.name} に移動ルート（Enemyroot）が1つも登録されていません！");
            enabled = false;
        }
    }

    void Update()
    {
        if (enemiesSpawnedCount >= totalEnemiesToSpawn) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject prefabToSpawn = enemyPrefabs[randomIndex];

        // このSpawner自身が置かれている座標に敵を生成
        GameObject enemyObj = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);

        Enemy mover = enemyObj.GetComponent<Enemy>();
        if (mover != null)
        {
            // 修正：登録された複数のルート（配列）をそのまま敵に渡す
            mover.waypoints = routeWaypoints;
        }

        enemiesSpawnedCount++;

        if (enemiesSpawnedCount >= totalEnemiesToSpawn && !isFinishedReported)
        {
            isFinishedReported = true;
            if (GameManager.instance != null)
            {
                GameManager.instance.NotifySpawnerFinished();
            }
        }
    }
}