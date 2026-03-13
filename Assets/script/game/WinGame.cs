using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WinGame : MonoBehaviour
{
    [Header("Các button nằm trong panel")]
    [SerializeField] private Button[] buttons;

    [Header("UI thắng thua")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject lostPanel;

    [Header("UI Text")]
    [SerializeField] private Text timeText;
    [SerializeField] private Text moveText;

    public int intMove = 20;
    private float timePlay;
    private bool isPlaying = true;

    private void Awake()
    {
        // Nếu chưa gán tay trong Inspector thì tự lấy toàn bộ Button con
        if (buttons == null || buttons.Length == 0)
        {
            buttons = GetComponentsInChildren<Button>(true);
        }

        UpdateMoveText();
    }

    private void Update()
    {
        CountTime();
    }

    private void CountTime()
    {
        if (!isPlaying) return;

        timePlay += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timePlay / 60);
        int seconds = Mathf.FloorToInt(timePlay % 60);

        if (timeText != null)
        {
            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void UpdateMoveText()
    {
        if (moveText != null)
        {
            moveText.text = "Move:" + intMove;
        }
    }

    // Gọi hàm này sau mỗi lần người chơi di chuyển / sắp xếp xong
    public void CheckWinCondition()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (!IsButtonValid(buttons[i]))
            {
                return; // Chỉ cần 1 button chưa đúng là chưa thắng
            }
        }

        Win();
    }

    private bool IsButtonValid(Button button)
    {
        SetDango setDango = button.GetComponent<SetDango>();
        if (setDango == null)
        {
            Debug.LogWarning($"Button {button.name} chưa gắn script SetDango.");
            return false;
        }

        int soLuongYeuCau = setDango.Soluong;

        // Lấy các phần tử con trực tiếp của button
        List<Image> childImages = new List<Image>();

        for (int i = 0; i < button.transform.childCount; i++)
        {
            Transform child = button.transform.GetChild(i);

            if (!child.gameObject.activeInHierarchy)
                continue;

            Image img = child.GetComponent<Image>();
            if (img != null && img.enabled && img.sprite != null)
            {
                childImages.Add(img);
            }
        }

        int childCount = childImages.Count;

        // Chỉ hợp lệ khi số phần tử con bằng 0 hoặc bằng Soluong
        if (childCount != 0 && childCount != soLuongYeuCau)
            return false;

        // Nếu rỗng thì hợp lệ
        if (childCount == 0)
            return true;

        // Nếu có phần tử con thì tất cả sprite phải giống nhau
        Sprite firstSprite = childImages[0].sprite;
        for (int i = 1; i < childImages.Count; i++)
        {
            if (childImages[i].sprite != firstSprite)
                return false;
        }

        return true;
    }

    public void Move()
    {
        // if (!isPlaying) return;
        if (intMove <= 0) return;

        intMove--;

        UpdateMoveText();

        Debug.Log("Move left: " + intMove);

        if (intMove <= 0)
        {
            Lost();
        }
    }

    private void Lost()
    {
        Debug.Log("Thua!");

        isPlaying = false;

        if (lostPanel != null)
            lostPanel.SetActive(true);
    }

    private void Win()
    {
        Debug.Log("Chiến thắng!");

        isPlaying = false;

        if (winPanel != null)
            winPanel.SetActive(true);
    }
}