
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class FishDrawingCanvas : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("그림판")]
    public Image drawingArea;

    [Header("붓 설정")]
    public int textureSize = 512;
    public int brushSize = 8;
    public Color brushColor = Color.black;

    [Header("지우개 버튼")]
    public TMP_Text eraserButtonText;

    [Header("색상 선택기")]
    public ColorPickerUI colorPicker;

    private Color selectedColor = Color.black;
    private bool isEraser = false;

    private Texture2D texture;
    private RectTransform rectTransform;
    private Color32[] pixels;
    private Vector2 previousPosition;
    private bool isDrawing;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        if (drawingArea == null)
            drawingArea = GetComponent<Image>();

        selectedColor = brushColor;

        CreateCanvas();
        UpdateEraserText();
    }

    void CreateCanvas()
    {
        texture = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        pixels = new Color32[textureSize * textureSize];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(0, 0, 0, 0);

        texture.SetPixels32(pixels);
        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, textureSize, textureSize),
            new Vector2(0.5f, 0.5f)
        );

        drawingArea.sprite = sprite;
        drawingArea.color = Color.white;
        drawingArea.preserveAspect = false;
        drawingArea.raycastTarget = true;
    }

    // 붓 크기 조절
    public void SetBrushSize(float size)
    {
        brushSize = Mathf.Clamp(
            Mathf.RoundToInt(size),
            1,
            40
        );
    }

    // 색상 저장
    public void SetBrushColor(Color color)
    {
        selectedColor = color;

        if (!isEraser)
            brushColor = selectedColor;
    }

    public void SetBlack() { SetBrushColor(Color.black); }
    public void SetRed() { SetBrushColor(Color.red); }
    public void SetBlue() { SetBrushColor(Color.blue); }
    public void SetGreen() { SetBrushColor(Color.green); }
    public void SetWhite() { SetBrushColor(Color.white); }

    // 지우개 ON / OFF
    public void ToggleEraser()
    {
        isEraser = !isEraser;

        if (isEraser)
        {
            brushColor = new Color(0, 0, 0, 0);
        }
        else
        {
            if (colorPicker != null)
            {
                selectedColor = colorPicker.GetSelectedColor();
            }

            brushColor = selectedColor;
        }

        UpdateEraserText();
    }

    // 지우개 글자 변경
    void UpdateEraserText()
    {
        if (eraserButtonText != null)
        {
            eraserButtonText.text = isEraser
                ? "Eraser ON"
                : "Eraser OFF";
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDrawing = true;

        if (GetTexturePosition(eventData, out Vector2 position))
        {
            previousPosition = position;
            DrawLine(position, position);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDrawing) return;

        if (GetTexturePosition(eventData, out Vector2 position))
        {
            DrawLine(previousPosition, position);
            previousPosition = position;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDrawing = false;
    }

    bool GetTexturePosition(
        PointerEventData eventData,
        out Vector2 position)
    {
        position = Vector2.zero;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
            return false;

        Rect rect = rectTransform.rect;

        float x = (localPoint.x - rect.xMin) / rect.width;
        float y = (localPoint.y - rect.yMin) / rect.height;

        if (x < 0 || x > 1 || y < 0 || y > 1)
            return false;

        position = new Vector2(
            x * (textureSize - 1),
            y * (textureSize - 1)
        );

        return true;
    }

    void DrawLine(Vector2 start, Vector2 end)
    {
        float distance = Vector2.Distance(start, end);
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance));

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            Vector2 point = Vector2.Lerp(start, end, t);

            DrawCircle(
                Mathf.RoundToInt(point.x),
                Mathf.RoundToInt(point.y)
            );
        }

        texture.SetPixels32(pixels);
        texture.Apply();
    }

    void DrawCircle(int centerX, int centerY)
    {
        int radius = Mathf.Max(1, brushSize);

        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                if (x * x + y * y > radius * radius)
                    continue;

                int pixelX = centerX + x;
                int pixelY = centerY + y;

                if (pixelX < 0 || pixelX >= textureSize ||
                    pixelY < 0 || pixelY >= textureSize)
                    continue;

                pixels[pixelY * textureSize + pixelX] = brushColor;
            }
        }
    }

    // 그림판 초기화
    public void ClearCanvas()
    {
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(0, 0, 0, 0);

        texture.SetPixels32(pixels);
        texture.Apply();
    }

    // 현재 그림을 새로운 Sprite로 복사
    public Sprite CreateFishSprite()
    {
        if (texture == null)
        {
            Debug.LogError("그림판이 아직 준비되지 않았습니다.");
            return null;
        }

        Texture2D copiedTexture = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        copiedTexture.filterMode = FilterMode.Bilinear;
        copiedTexture.wrapMode = TextureWrapMode.Clamp;

        copiedTexture.SetPixels32(texture.GetPixels32());
        copiedTexture.Apply();

        Sprite newSprite = Sprite.Create(
            copiedTexture,
            new Rect(0, 0, textureSize, textureSize),
            new Vector2(0.5f, 0.5f),
            100f
        );

        newSprite.name = "CustomFishSprite";

        return newSprite;
    }
}
