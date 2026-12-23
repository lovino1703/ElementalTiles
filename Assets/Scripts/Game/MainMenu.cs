using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện để chuyển cảnh

public class MainMenu : MonoBehaviour
{
    // Hàm này sẽ được gọi khi bấm nút "Bắt Đầu"
    public void PlayGame()
    {
        // Tải cảnh chơi game. Giả sử cảnh game của bạn tên là "SampleScene"
        // (Nếu bạn đã đổi tên cảnh game, hãy thay chữ "SampleScene" bằng tên đó nhé)
        SceneManager.LoadScene("SampleScene");
    }

    // Hàm này sẽ được gọi khi bấm nút "Thoát"
    public void QuitGame()
    {
        Debug.Log("Đã thoát game!"); // Chỉ hiện trên Console để test
        Application.Quit(); // Lệnh này sẽ đóng game (chỉ hoạt động khi đã Build ra file .exe)
    }
}