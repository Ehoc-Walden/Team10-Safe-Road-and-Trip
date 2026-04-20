using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Tooltip("目标场景名称（必须在 Build Settings 中）")]
    public string targetSceneName = "Rule";  // 默认设置为 "Rule"，您也可以在 Inspector 中修改

    public void LoadTargetScene()
    {
        if (Application.CanStreamedLevelBeLoaded(targetSceneName))
        {
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogError($"场景 '{targetSceneName}' 不存在或未添加到 Build Settings。");
        }
    }
}