using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    public float moveDistance = 100f;
    public float moveDuration = 0.3f;
    private int count;

    private RectTransform lastChild;
    private Vector2 originalPos;
    private bool isUp = false;
    private Coroutine moveCoroutine;
    private string originalTag;

    void Start()
    {
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(OnButtonClicked);

        UpdateLastChildInfo();
    }

    void UpdateLastChildInfo()
    {
        if (count > 0)
        {
            lastChild = transform.GetChild(transform.childCount - 1).GetComponent<RectTransform>();
            originalPos = lastChild.anchoredPosition;
            originalTag = lastChild.gameObject.tag;
        }
        else
        {
            lastChild = null;
        }
    }

    void OnButtonClicked()
    {
        count = 0;

        foreach (Transform child in transform)
        {
            if (!child.CompareTag("Move"))
            {
                count++;
            }
        }

        GameObject movedObject = null;

        try
        {
            movedObject = GameObject.FindGameObjectWithTag("Move");
        }
        catch
        {
            Debug.LogWarning("Tag Move chưa được tạo trong Unity.");
            return;
        }

        if (movedObject != null)
        {
            // Nếu button hiện tại còn chỗ
            if (count < GetComponent<SetDango>().Soluong)
            {
                RectTransform movedRect = movedObject.GetComponent<RectTransform>();
                if (movedRect == null) return;

                // Đưa object sang button hiện tại
                movedRect.SetParent(transform, false);
                movedRect.SetAsLastSibling();

                // Tính vị trí đúng của phần tử cuối
                Vector2 targetPos = GetNextChildTargetPosition();

                if (moveCoroutine != null)
                    StopCoroutine(moveCoroutine);

                moveCoroutine = StartCoroutine(SmoothMove(movedRect, targetPos, moveDuration));

                // Trả tag về mặc định
                movedObject.tag = "Untagged";

                // cập nhật lại dữ liệu button này
                UpdateLastChildInfo();
                transform.parent.GetComponent<WinGame>().CheckWinCondition();
                transform.parent.GetComponent<WinGame>().Move();
            }

            return;
        }

        // Nếu chưa có object nào đang Move thì dùng logic cũ: nhấc phần tử cuối lên
        UpdateLastChildInfo();
        if (lastChild == null) return;

        // lastChild.transform.SetParent(transform.parent, true);
        lastChild.gameObject.tag = "Move";

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        // Vector2 upPos = originalPos + new Vector2(0, moveDistance);
        RectTransform buttonRect = GetComponent<RectTransform>();
        float buttonHeight = buttonRect.rect.height;
        float childHeight = lastChild.rect.height;

        Vector2 upPos = new Vector2(0, buttonHeight + childHeight/2f);

        isUp = true;
        moveCoroutine = StartCoroutine(SmoothMove(lastChild, upPos, moveDuration));
    }
    Vector2 GetNextChildTargetPosition()
    {
        int childCount = count; // số image hiện tại
        RectTransform buttonRect = GetComponent<RectTransform>();

        float buttonHeight = buttonRect.rect.height;
        float bottomOffset = 180f;
        float availableHeight = buttonHeight - bottomOffset;

        if (availableHeight <= 0 || childCount >= 3)
            return Vector2.zero;

        float itemHeight = availableHeight / 3f; // luôn chia 3, không chia childCount

        float y = bottomOffset + itemHeight * (childCount + 0.5f);

        return new Vector2(0f, y);
    }

    IEnumerator SmoothMove(RectTransform target, Vector2 endPos, float duration)
    {
        Vector2 startPos = target.anchoredPosition;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = Mathf.SmoothStep(0f, 1f, t);
            target.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        target.anchoredPosition = endPos;
    }
}