
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ColorPickerUI : MonoBehaviour,
    IPointerDownHandler, IDragHandler
{
    public Image colorPickerArea;
    public Slider brightnessSlider;
    public Image currentColorPreview;
    public FishDrawingCanvas drawingCanvas;

    private Texture2D colorTexture;
    private RectTransform rectTransform;

    private float hue;
    private float saturation = 1f;
    private float brightness = 1f;

    void Start()
    {
        rectTransform = colorPickerArea.GetComponent<RectTransform>();

        CreateColorTexture();

        brightnessSlider.minValue = 0f;
        brightnessSlider.maxValue = 1f;
        brightnessSlider.value = 1f;

        brightnessSlider.onValueChanged.AddListener(SetBrightness);

        UpdateSelectedColor();
    }

    void CreateColorTexture()
    {
        int width = 512;
        int height = 256;

        colorTexture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        colorTexture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float h = (float)x / (width - 1);
                float s = (float)y / (height - 1);

                colorTexture.SetPixel(
                    x,
                    y,
                    Color.HSVToRGB(h, s, 1f)
                );
            }
        }

        colorTexture.Apply();

        Sprite sprite = Sprite.Create(
            colorTexture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f)
        );

        colorPickerArea.sprite = sprite;
        colorPickerArea.color = Color.white;
        colorPickerArea.preserveAspect = false;
        colorPickerArea.raycastTarget = true;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SelectColor(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        SelectColor(eventData);
    }

    void SelectColor(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
            return;

        Rect rect = rectTransform.rect;

        float x = Mathf.Clamp01(
            (localPoint.x - rect.xMin) / rect.width
        );

        float y = Mathf.Clamp01(
            (localPoint.y - rect.yMin) / rect.height
        );

        hue = x;
        saturation = y;

        UpdateSelectedColor();
    }

    public void SetBrightness(float value)
    {
        brightness = Mathf.Clamp01(value);
        UpdateSelectedColor();
    }

    // 현재 선택된 색상 반환
    public Color GetSelectedColor()
    {
        return Color.HSVToRGB(
            hue,
            saturation,
            brightness
        );
    }

    void UpdateSelectedColor()
    {
        Color selectedColor = GetSelectedColor();

        currentColorPreview.color = selectedColor;

        if (drawingCanvas != null)
        {
            drawingCanvas.SetBrushColor(selectedColor);
        }
    }
}
