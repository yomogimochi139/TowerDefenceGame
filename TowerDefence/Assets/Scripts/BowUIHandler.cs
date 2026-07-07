using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BowUIHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("ドラッグして生成するプレハブ")]
    public GameObject prefabToSpawn;

    [Header("ターゲットのタグ（例: Bow または Trap）")]
    public string targetTag = "Bow";

    [Header("配置できるマスのタグ（例: Node または RoadNode）")]
    public string placementNodeTag = "Node";

    [Header("最大配置可能数")]
    public int maxPlacementCount = 5;

    private GameObject draggedObject;
    private Image buttonImage;
    private bool isMaxLimitReached = false;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
    }

    void Update()
    {
        // 1. 現在ステージ上に配置されている対象の数を数える
        int currentPlacedCount = GameObject.FindGameObjectsWithTag(targetTag).Length;

        // 2. 配置数が上限に達しているかチェック
        if (currentPlacedCount >= maxPlacementCount)
        {
            if (!isMaxLimitReached)
            {
                isMaxLimitReached = true;
                if (buttonImage != null)
                {
                    // アイコンをグレーアウト（薄暗く）する
                    buttonImage.color = new Color(0.5f, 0.5f, 0.5f, 1.0f);
                }
            }
        }
        else
        {
            if (isMaxLimitReached)
            {
                isMaxLimitReached = false;
                if (buttonImage != null)
                {
                    // 上限以下になったら元の明るさに戻す（壊されたり売却されたとき用）
                    buttonImage.color = Color.white;
                }
            }
        }
    }

    // ドラッグ開始
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 上限に達している場合は、ドラッグの処理を完全に無視する
        if (isMaxLimitReached)
        {
            Debug.LogWarning("配置最大数に達しているため、ドラッグできません！");
            return;
        }

        if (prefabToSpawn != null)
        {
            // マウス位置にプレハブを生成
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(eventData.position);
            mousePos.z = 0;
            draggedObject = Instantiate(prefabToSpawn, mousePos, Quaternion.identity);

            // ドラッグ中は判定を一時的にすり抜けるようにする
            var collider = draggedObject.GetComponent<Collider2D>();
            if (collider != null) collider.enabled = false;
        }
    }

    // ドラッグ中
    public void OnDrag(PointerEventData eventData)
    {
        if (draggedObject != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(eventData.position);
            mousePos.z = 0;
            draggedObject.transform.position = mousePos;
        }
    }

    // ドラッグ終了
    public void OnEndDrag(PointerEventData eventData)
    {
        if (draggedObject == null) return;

        // 【重要】UIのタッチ位置から、ゲーム世界（2D空間）の正しい座標を計算する
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(eventData.position.x, eventData.position.y, Camera.main.nearClipPlane));
        mouseWorldPos.z = 0; // 2DゲームなのでZ軸は0に固定

        // 計算した正しい世界座標を使ってレイキャストを飛ばす
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);

        // 正しいタグのマス（Node）の上にドロップされた場合
        if (hit.collider != null && hit.collider.CompareTag(placementNodeTag))
        {
            // マスの真ん中の座標（世界座標）にぴったり配置！
            draggedObject.transform.position = new Vector3(hit.collider.transform.position.x, hit.collider.transform.position.y, 0);

            // コライダーを有効化してタグを付与
            var collider = draggedObject.GetComponent<Collider2D>();
            if (collider != null) collider.enabled = true;

            draggedObject.tag = targetTag;

            Debug.Log($"{targetTag} の配置に成功しました！ 座標: {draggedObject.transform.position}");
        }
        else
        {
            // 間違った場所なら消去
            Destroy(draggedObject);
            Debug.Log("配置できない場所です。");
        }

        draggedObject = null;
    }
}