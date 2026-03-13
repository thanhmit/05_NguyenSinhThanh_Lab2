using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(Image))]
public class SetImage : MonoBehaviour
{
    public bool isWidth = true;
    public float targetWidth;

    private Image img;
    private RectTransform rt;

    private void Awake()
    {
        Cache();
        UpdateSize();
    }

    private void OnEnable()
    {
        Cache();
        UpdateSize();
    }

    private void OnValidate()
    {
        Cache();
        UpdateSize();
    }

    private void Cache()
    {
        if (img == null) img = GetComponent<Image>();
        if (rt == null) rt = GetComponent<RectTransform>();
    }

    public void UpdateSize()
    {
        if (img == null || rt == null || img.sprite == null) return;

        float originalWidth = img.sprite.rect.width;
        float originalHeight = img.sprite.rect.height;

        if (originalWidth <= 0 || originalHeight <= 0) return;

        if (isWidth)
        {
            float width = targetWidth > 0 ? targetWidth : rt.rect.width;
            float newHeight = width * (originalHeight / originalWidth);

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
        }
        else
        {
            float height = rt.rect.height;
            float newWidth = height * (originalWidth / originalHeight);

            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
        }
    }
}