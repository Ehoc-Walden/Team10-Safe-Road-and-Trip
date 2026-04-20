using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadStartScene : MonoBehaviour
{
    /// <summary>
    /// 加载名为 "Start Scene" 的场景
    /// </summary>
    public void BackToStartScene()
    {
        // 检查场景是否存在于 Build Settings 中
        if (Application.CanStreamedLevelBeLoaded("Start Scene"))
        {
            SceneManager.LoadScene("Start Scene");
        }
        else
        {
            Debug.LogError("场景 'Start Scene' 未在 Build Settings 中添加，请检查。");
        }
    }
}