using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GridManager : MonoBehaviour
{
    [Header("Cấu hình bàn cờ")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 6;
    [SerializeField] private float spacing = 1.1f;

    [Header("Prefabs")]
    [SerializeField] private Tile tilePrefab;

    [Header("Hình ảnh Nguyên Tố")]
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite fireSprite;
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite iceSprite;
    [SerializeField] private Sprite earthSprite;
    [SerializeField] private Sprite obstacleSprite;
    [SerializeField] private Sprite plantSprite;

    [Header("Hệ thống Game")]
    public ElementType currentElementInHand;
    private int score = 0;
    private bool isGameOver = false;

    // --- BIẾN KIỂM SOÁT RANDOM ---
    private ElementType lastPickedElement = ElementType.Empty;
    private int consecutivePickCount = 0; // Đếm số lần lặp liên tiếp

    [Header("Giao diện UI")]
    [SerializeField] private Image nextElementImage;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    private Tile[,] grid;

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreUI();

        GenerateGrid();
        PickRandomElement();
    }

    private void GenerateGrid()
    {
        grid = new Tile[width, height];
        float offsetX = (width - 1) * spacing / 2f;
        float offsetY = (height - 1) * spacing / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 spawnPos = new Vector3(x * spacing - offsetX, y * spacing - offsetY, 0);
                Tile spawnedTile = Instantiate(tilePrefab, spawnPos, Quaternion.identity, transform);
                spawnedTile.name = $"Tile_{x}_{y}";
                spawnedTile.Init(x, y, this);
                grid[x, y] = spawnedTile;

                ElementType randomType = ElementType.Empty;
                float rand = Random.value;

                if (rand < 0.15f) randomType = ElementType.Fire;
                else if (rand < 0.30f) randomType = ElementType.Ice;
                else if (rand < 0.45f) randomType = ElementType.Earth;
                else if (rand < 0.55f) randomType = ElementType.Obstacle;

                if (randomType != ElementType.Empty && randomType != ElementType.Obstacle)
                {
                    bool hasConflict = false;
                    if (x > 0 && WillReact(randomType, grid[x - 1, y].currentType)) hasConflict = true;
                    if (y > 0 && WillReact(randomType, grid[x, y - 1].currentType)) hasConflict = true;
                    if (hasConflict) randomType = ElementType.Empty;
                }

                spawnedTile.SetType(randomType, false);
            }
        }
    }

    private bool WillReact(ElementType type1, ElementType type2)
    {
        if (type1 == ElementType.Empty || type2 == ElementType.Empty) return false;
        if (type1 == ElementType.Obstacle || type2 == ElementType.Obstacle) return false;

        if ((type1 == ElementType.Water && type2 == ElementType.Fire) || (type1 == ElementType.Fire && type2 == ElementType.Water)) return true;
        if ((type1 == ElementType.Fire && type2 == ElementType.Ice) || (type1 == ElementType.Ice && type2 == ElementType.Fire)) return true;
        if ((type1 == ElementType.Water && type2 == ElementType.Ice) || (type1 == ElementType.Ice && type2 == ElementType.Water)) return true;
        if ((type1 == ElementType.Water && type2 == ElementType.Earth) || (type1 == ElementType.Earth && type2 == ElementType.Water)) return true;

        if (type1 == ElementType.Ice && type2 == ElementType.Ice) return true;

        return false;
    }

    private void PickRandomElement()
    {
        ElementType[] placeableElements = { ElementType.Water, ElementType.Fire, ElementType.Ice, ElementType.Earth };

        ElementType pickedElement = ElementType.Empty;

        // VÒNG LẶP CHỐNG TRÙNG LẶP:
        // Nếu viên gạch vừa bốc giống y hệt viên trước đó VÀ đã lặp lại đủ 2 lần -> Bốc lại viên khác!
        do
        {
            int randomIndex = Random.Range(0, placeableElements.Length);
            pickedElement = placeableElements[randomIndex];
        }
        while (pickedElement == lastPickedElement && consecutivePickCount >= 2);

        // Cập nhật biến đếm
        if (pickedElement == lastPickedElement)
        {
            consecutivePickCount++; // Tăng đếm nếu vẫn bốc trúng cục cũ (nhưng tối đa là 2 do đã bị chặn ở trên)
        }
        else
        {
            lastPickedElement = pickedElement;
            consecutivePickCount = 1; // Reset lại đếm nếu bốc được cục mới
        }

        currentElementInHand = pickedElement;
        if (nextElementImage != null) nextElementImage.sprite = GetSpriteForElement(currentElementInHand);
    }

    public Sprite GetSpriteForElement(ElementType type)
    {
        switch (type)
        {
            case ElementType.Fire: return fireSprite;
            case ElementType.Water: return waterSprite;
            case ElementType.Ice: return iceSprite;
            case ElementType.Earth: return earthSprite;
            case ElementType.Obstacle: return obstacleSprite;
            case ElementType.Plant: return plantSprite;
            default: return emptySprite;
        }
    }

    public void OnTileHoverEnter(Tile tile) { }
    public void OnTileHoverExit(Tile tile) { }

    public void OnTileClicked(Tile tile)
    {
        if (isGameOver) return;

        if (tile.currentType == ElementType.Empty)
        {
            tile.SetType(currentElementInHand);
            AudioManager.Instance.PlayPlaceSound();

            StartCoroutine(ResolveReactionsRoutine(tile));
            PickRandomElement();
        }
    }

    private IEnumerator ResolveReactionsRoutine(Tile centerTile)
    {
        yield return new WaitForSeconds(0.1f);

        int x = centerTile.x;
        int y = centerTile.y;
        ElementType centerType = centerTile.currentType;

        if (centerType == ElementType.Empty) yield break;

        Vector2Int[] directions = new Vector2Int[] { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(-1, 0), new Vector2Int(1, 0) };

        bool centerNeedsToVanish = false;
        ElementType centerNewType = centerType;
        List<Tile> tilesToTriggerChain = new List<Tile>();
        int comboCount = 0;

        bool hasPlanted = false;
        bool hasFrozen = false; // <--- MỚI: Đánh dấu để phát âm thanh Đóng Băng

        foreach (Vector2Int dir in directions)
        {
            int nx = x + dir.x;
            int ny = y + dir.y;

            if (IsValidPosition(nx, ny))
            {
                Tile neighbor = grid[nx, ny];
                ElementType neighborType = neighbor.currentType;

                if (neighborType == ElementType.Empty) continue;

                if ((centerType == ElementType.Water && neighborType == ElementType.Fire) || (centerType == ElementType.Fire && neighborType == ElementType.Water))
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Empty, false);
                    centerNeedsToVanish = true;
                    comboCount++;
                }
                else if (centerType == ElementType.Fire && neighborType == ElementType.Ice)
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Water, true);
                    centerNeedsToVanish = true;
                    comboCount++;
                    tilesToTriggerChain.Add(neighbor);
                }
                else if (centerType == ElementType.Ice && neighborType == ElementType.Fire)
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Empty, false);
                    centerNewType = ElementType.Water;
                    comboCount++;
                }
                else if (centerType == ElementType.Ice && neighborType == ElementType.Water)
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Ice, true);
                    comboCount++;
                    hasFrozen = true; // <--- Ghi nhận có sự kiện đóng băng
                    tilesToTriggerChain.Add(neighbor);
                }
                else if (centerType == ElementType.Water && neighborType == ElementType.Ice)
                {
                    centerNewType = ElementType.Ice;
                    hasFrozen = true; // <--- Ghi nhận có sự kiện đóng băng
                    comboCount++;
                }
                else if (centerType == ElementType.Water && neighborType == ElementType.Earth)
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Plant, true);
                    centerNeedsToVanish = true;
                    hasPlanted = true;
                    AddScore(10);
                }
                else if (centerType == ElementType.Earth && neighborType == ElementType.Water)
                {
                    neighbor.PlayReactionAnimation();
                    neighbor.SetType(ElementType.Empty, false);
                    centerNewType = ElementType.Plant;
                    hasPlanted = true;
                    AddScore(10);
                }
            }
        }

        if (centerNeedsToVanish)
        {
            centerTile.PlayReactionAnimation();
            centerTile.SetType(ElementType.Empty, false);
        }
        else if (centerNewType != centerType)
        {
            centerTile.PlayReactionAnimation();
            centerTile.SetType(centerNewType, true);
            tilesToTriggerChain.Add(centerTile);
        }

        // --- PHÂN LOẠI ÂM THANH PHẢN ỨNG ---
        if (comboCount > 0 || hasPlanted)
        {
            if (hasPlanted)
            {
                AudioManager.Instance.PlayScoreSound(); // Ưu tiên 1: Tiếng trồng cây (Ting)
            }
            else if (hasFrozen)
            {
                AudioManager.Instance.PlayFreezeSound(); // Ưu tiên 2: Tiếng đóng băng (Rắc rắc)
            }
            else
            {
                AudioManager.Instance.PlayReactSound(); // Cuối cùng: Tiếng dập lửa (Xèo xèo)
            }

            if (comboCount >= 2)
            {
                Camera.main.transform.DOShakePosition(0.3f, 0.2f);
            }
        }

        if (tilesToTriggerChain.Count > 0)
        {
            yield return new WaitForSeconds(0.25f);
            foreach (Tile t in tilesToTriggerChain) StartCoroutine(ResolveReactionsRoutine(t));
        }
        else
        {
            CheckGameOver();
        }
    }

    private void AddScore(int amount) { score += amount; UpdateScoreUI(); }
    private void UpdateScoreUI() { if (scoreText != null) scoreText.text = "Score: " + score.ToString(); }

    private void CheckGameOver()
    {
        bool hasEmptySpace = false;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y].currentType == ElementType.Empty) { hasEmptySpace = true; break; }
            }
            if (hasEmptySpace) break;
        }

        if (!hasEmptySpace)
        {
            isGameOver = true;
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                if (finalScoreText != null) finalScoreText.text = "ĐIỂM CỦA BẠN: " + score.ToString();
            }
        }
    }

    public void RestartGame() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    private bool IsValidPosition(int x, int y) { return x >= 0 && x < width && y >= 0 && y < height; }
}