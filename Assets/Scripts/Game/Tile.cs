using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using DG.Tweening; // THÊM DÒNG NÀY ĐỂ KÍCH HOẠT DOTWEEN

public enum ElementType
{
    Empty,
    Fire,
    Water,
    Ice,
    Earth,
    Obstacle,
    Plant
}

public class Tile : MonoBehaviour
{
    [Header("Thông tin vị trí")]
    public int x;
    public int y;
    public ElementType currentType = ElementType.Empty;

    [Header("Thành phần hiển thị")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer highlightRenderer;

    private GridManager gridManager;
    private Tween currentAnimation; // Biến lưu trữ hoạt ảnh hiện tại để tránh xung đột

    public void Init(int x, int y, GridManager manager)
    {
        this.x = x;
        this.y = y;
        this.gridManager = manager;
        UpdateVisual();
        SetHighlight(false);
    }

    public void SetType(ElementType newType, bool withAnimation = true)
    {
        currentType = newType;
        UpdateVisual();

        // NẾU CÓ YÊU CẦU HOẠT ẢNH VÀ Ô ĐÓ KHÔNG PHẢI LÀ Ô TRỐNG
        if (withAnimation && newType != ElementType.Empty)
        {
            PlaySpawnAnimation();
        }
    }

    private void UpdateVisual()
    {
        if (gridManager == null) return;
        spriteRenderer.sprite = gridManager.GetSpriteForElement(currentType);
    }

    public void SetHighlight(bool active)
    {
        if (highlightRenderer != null)
        {
            highlightRenderer.enabled = active;
        }
    }

    // --- HOẠT ẢNH DOTWEEN ---
    private void PlaySpawnAnimation()
    {
        // 1. Dọn dẹp hoạt ảnh cũ nếu nó đang chạy dở
        if (currentAnimation != null && currentAnimation.IsActive())
        {
            currentAnimation.Kill();
        }

        // 2. Ép hình ảnh xẹp xuống nhỏ xíu (Scale = 0.5)
        transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        // 3. Phóng to nảy lên kích thước gốc (Scale = 1) với hiệu ứng Overshoot (lố đà)
        currentAnimation = transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack);
    }

    public void PlayReactionAnimation()
    {
        if (currentAnimation != null && currentAnimation.IsActive()) currentAnimation.Kill();

        // Hiệu ứng rung nhẹ trước khi bốc hơi
        currentAnimation = transform.DOShakeScale(0.3f, 0.5f).OnComplete(() => {
            // Sau khi rung xong, đặt lại scale chuẩn
            transform.localScale = Vector3.one;
        });
    }

    // --- CÁC SỰ KIỆN TƯƠNG TÁC ---

    private void OnMouseEnter()
    {
        SetHighlight(true);
        // Tùy chọn: Thêm hiệu ứng phình to nhẹ khi rê chuột vào
        if (currentType != ElementType.Empty)
        {
            transform.DOScale(1.1f, 0.1f);
        }
    }

    private void OnMouseExit()
    {
        SetHighlight(false);
        // Trả lại kích thước cũ khi chuột đi ra
        transform.DOScale(1f, 0.1f);
    }

    private void OnMouseDown()
    {
        gridManager.OnTileClicked(this);
    }
}