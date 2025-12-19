using UnityEngine;
using TMPro;                // Thư viện TextMeshPro
using UnityEngine.SceneManagement;
using System.Collections;

public class EndingController : MonoBehaviour
{
    [Header("UI Objects")]
    public GameObject toBeContinuedObj; // Object chứa chữ To Be Continued
    public TextMeshProUGUI typeTextComponent; // Kéo chính cái Text đó vào đây để code điều khiển nội dung
    public RectTransform creditsRect;   // Kéo object chứa danh sách Credit vào đây

    [Header("Settings")]
    public string content = "TO BE CONTINUED..."; // Nội dung chữ muốn gõ
    public float typingSpeed = 0.15f;   // Tốc độ gõ từng chữ
    public float waitAfterTyping = 2f;  // Thời gian chờ sau khi gõ xong trước khi chuyển cảnh

    [Header("Scrolling Settings")]
    public float scrollSpeed = 100f;
    public string mainMenuScene = "MainMenu";

    private bool startScrolling = false;

    void Start()
    {
        StartCoroutine(PlayEndingSequence());
    }

    void Update()
    {
        // Logic chạy chữ Credit (Giữ nguyên của bạn)
        if (startScrolling)
        {
            creditsRect.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

            if (creditsRect.anchoredPosition.y > 4000f)
            {
                startScrolling = false;
                ReturnToMenu();
            }
        }

        // Bấm chuột để bỏ qua
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0))
        {
            ReturnToMenu();
        }
    }

    IEnumerator PlayEndingSequence()
    {
        // BƯỚC 1: CHUẨN BỊ
        toBeContinuedObj.SetActive(true);      // Bật object lên
        creditsRect.gameObject.SetActive(false); // Giấu Credit

        // Xóa sạch chữ cũ để bắt đầu gõ
        typeTextComponent.text = "";

        // BƯỚC 2: CHẠY HIỆU ỨNG GÕ CHỮ (TYPEWRITER)
        foreach (char letter in content.ToCharArray())
        {
            typeTextComponent.text += letter; // Thêm từng chữ cái
            yield return new WaitForSeconds(typingSpeed); // Đợi xíu rồi gõ chữ tiếp
        }

        // BƯỚC 3: CHỜ NGƯỜI CHƠI ĐỌC
        yield return new WaitForSeconds(waitAfterTyping);

        // BƯỚC 4: ẨN CHỮ, HIỆN CREDITS
        toBeContinuedObj.SetActive(false);
        creditsRect.gameObject.SetActive(true);

        startScrolling = true; // Bắt đầu cho Update chạy chữ lên
    }

    void ReturnToMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }
}