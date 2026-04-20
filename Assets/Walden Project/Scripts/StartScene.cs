using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    public GameObject panel_1;
    public GameObject panel_2;

    [Header("音频组件")]
    public AudioSource bgmAudioSource;

    [Header("UI 控制")]
    public Button bgmButton;       // 背景音乐开关按钮
    public Slider bgmSlider;      // 音量滑动条
    private float savedVolume;    // 静音前保存音量
    private bool isMusicOn = true;

    // Start is called before the first frame update
    void Start()
    {
        // 读取保存的音量
        float volume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        bgmAudioSource.volume = volume;
        bgmSlider.value = volume;

        // 读取音乐状态
        isMusicOn = PlayerPrefs.GetInt("BGMIsOn", 1) == 1;

        // 绑定 UI 事件
        bgmButton.onClick.AddListener(OnSwitchBGM);
        bgmSlider.onValueChanged.AddListener(OnVolumeChange);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowGo(GameObject go)
    {
        go.SetActive(true);
    }

    public void Close(GameObject go)
    {
        go.SetActive(false);
    }

    public void ChangeLast()
    {
        panel_1.SetActive(true);
        panel_2.SetActive(false);
    }

    public void ChangeNext()
    {
        panel_2.SetActive(true);
        panel_1.SetActive(false);
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 按钮：开关背景音乐
    /// </summary>
    void OnSwitchBGM()
    {
        isMusicOn = !isMusicOn;

        if (isMusicOn)
        {
            // 打开音乐
            bgmAudioSource.volume = savedVolume;
            bgmSlider.value = savedVolume;
        }
        else
        {
            // 关闭音乐
            savedVolume = bgmAudioSource.volume;
            bgmAudioSource.volume = 0;
        }

        // 保存设置
        PlayerPrefs.SetInt("BGMIsOn", isMusicOn ? 1 : 0);
    }

    /// <summary>
    /// 滑动条改变音量
    /// </summary>
    void OnVolumeChange(float value)
    {
        bgmAudioSource.volume = value;
        PlayerPrefs.SetFloat("BGMVolume", value);

        // 音量>0 自动打开音乐
        if (value > 0 && !isMusicOn)
        {
            isMusicOn = true;
            PlayerPrefs.SetInt("BGMIsOn", 1);
        }
    }
}
