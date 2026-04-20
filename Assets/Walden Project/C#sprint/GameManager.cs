using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject UI;
    public Text score;
    private int s;
    public GameObject win;
    public GameObject lose;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    // 当刚体物体进入触发区域时自动调用
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag);

        // 可以通过标签判断具体对象
        if (other.tag==("Car"))
        {
            Cursor.lockState = CursorLockMode.None;
            UI.SetActive(true);
        }
        if (other.tag == ("Red"))
        {
            s++;
            score.text = s + "";
        }
        if (other.tag == ("yellow"))
        {
            if (s < 4)
            {
                lose.SetActive(true);
            }
            else
            {
                win.SetActive(true);
            }
        }
    }
    public void reStart()
    { 
    
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
