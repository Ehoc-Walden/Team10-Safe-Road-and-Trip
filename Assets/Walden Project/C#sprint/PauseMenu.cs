using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 按 Esc 键弹出/关闭菜单，并提供返回主菜单功能
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public GameObject menuPanel;          // 菜单面板（需在 Inspector 中拖入）
    public string mainMenuSceneName = "Start Scene";  // 主菜单场景名称（可改）

    private bool isMenuOpen = false;

    void Update()
    {
        // 按下 Esc 键时切换菜单显示状态
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    /// <summary>
    /// 打开菜单（暂停游戏时间，显示鼠标）
    /// </summary>
    public void OpenMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
            isMenuOpen = true;

            // 暂停游戏逻辑（可选）
            Time.timeScale = 0f;

            // 显示并锁定鼠标（可选，适合第一人称游戏）
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    /// <summary>
    /// 关闭菜单（恢复游戏时间，隐藏鼠标）
    /// </summary>
    public void CloseMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            isMenuOpen = false;

            // 恢复游戏
            Time.timeScale = 1f;

            // 隐藏并锁定鼠标（根据项目需要可注释）
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>
    /// 返回主菜单场景（并确保时间恢复）
    /// </summary>
    public void ReturnToMainMenu()
    {
        // 确保游戏时间恢复正常（避免主菜单也被暂停）
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 加载主菜单场景
        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
        else
            Debug.LogError($"场景 '{mainMenuSceneName}' 未在 Build Settings 中添加！");
    }
}