using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSceneButton : MonoBehaviour
{
    public GameObject panel_1;
    public GameObject panel_2;


    // Start is called before the first frame update
    void Start()
    {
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
}
