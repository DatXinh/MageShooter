using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class SceneChange : MonoBehaviour
{
    [SerializeField] private string sceneName; // tuỳ chọn: gõ tên scene trong Inspector

    // Gọi từ Button (không tham số): kéo GameObject chứa component này vào OnClick và chọn SceneChange.LoadScene
    public void LoadScene()
    {
        LoadSceneByName(sceneName);
    }

    // Gọi từ Button (có thể truyền tên trực tiếp từ Inspector OnClick)
    public void LoadSceneByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.LogWarning("SceneChange: scene name is empty.");
            return;
        }

        if (!IsSceneInBuild(name))
        {
            Debug.LogWarning($"SceneChange: Scene '{name}' not found in Build Settings.");
            // vẫn cố load để tiện debug; nếu muốn ngăn, return ở đây
        }

        SceneManager.LoadScene(name);
    }

    private bool IsSceneInBuild(string name)
    {
        int count = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < count; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string n = Path.GetFileNameWithoutExtension(path);
            if (n == name) return true;
        }
        return false;
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
