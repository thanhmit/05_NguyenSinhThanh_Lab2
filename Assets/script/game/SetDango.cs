using UnityEngine;

[ExecuteAlways]
public class SetDango : MonoBehaviour
{
    public int Soluong = 3;
    public float bottomOffset = 180f;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        Arrange();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying)
        {
            Arrange();
        }
    }
#endif

    public void Arrange()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        float buttonHeight = rectTransform.rect.height;
        float availableHeight = buttonHeight - bottomOffset;
        if (availableHeight <= 0) return;

        // Luôn chia theo 3 phần tử cố định
        float itemSize = availableHeight / (float)Soluong;

        int childCount = transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            RectTransform child = transform.GetChild(i) as RectTransform;
            if (child == null) continue;

            child.anchorMin = new Vector2(0.5f, 0f);
            child.anchorMax = new Vector2(0.5f, 0f);
            child.pivot = new Vector2(0.5f, 0.5f);

            child.sizeDelta = new Vector2(itemSize, itemSize);

            float y = bottomOffset + itemSize * (i + 0.5f);
            child.anchoredPosition = new Vector2(0f, y);
        }
    }
}