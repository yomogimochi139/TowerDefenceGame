using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private bool isGameOver = false;
    private bool isGameClear = false;

    // ステージの敵生成（ウェーブ）がすべて終わったかどうかを管理するフラグ
    [HideInInspector]
    public bool isAllWavesFinished = false;

    // シーン内にあるSpawnerの数と、終了した数を数えるカウンター
    private int totalSpawners = 0;
    private int finishedSpawnersCount = 0;

    [Header("遷移先のシーン名")]
    public string gameClearSceneName = "GameClearScene";
    public string gameOverSceneName = "GameOverScene";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // 【修正ポイント】ゲーム開始時に、シーン内にある「EnemySpawner」の総数を自動で数える
        totalSpawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None).Length;
        Debug.Log($"シーン内のSpawnerの数: {totalSpawners}");
    }

    void Update()
    {
        if (isGameOver || isGameClear) return;

        // 全ての敵生成が終了している場合のみ、全滅チェックを行う
        if (isAllWavesFinished)
        {
            int currentEnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

            // 敵が0匹になったらゲームクリア
            if (currentEnemyCount == 0)
            {
                GameClear();
            }
        }
    }

    // 【修正ポイント】それぞれのSpawnerから「自分のノルマ分は出し切ったよ」という報告を受け取る関数
    public void NotifySpawnerFinished()
    {
        finishedSpawnersCount++;

        // 3つすべてのSpawnerが報告を終えたら、全体の全滅チェックモードをONにする
        if (finishedSpawnersCount >= totalSpawners)
        {
            isAllWavesFinished = true;
            Debug.Log("【すべてのSpawnerが終了】全滅チェックを開始します。");
        }
    }

    void GameClear()
    {
        isGameClear = true;
        Debug.Log("【GAME CLEAR】シーンを遷移します：" + gameClearSceneName);
        SceneManager.LoadScene(gameClearSceneName);
    }

    public void GameOver()
    {
        if (isGameOver || isGameClear) return;

        isGameOver = true;
        Debug.Log("【GAME OVER】シーンを遷移します：" + gameOverSceneName);
        SceneManager.LoadScene(gameOverSceneName);
    }
}