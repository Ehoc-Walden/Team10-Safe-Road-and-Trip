using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public int i = 0;
    public Text tex;
    public Material mat;
   public  GameObject obj,obj1,obj2;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("LightEvent");
    }
    IEnumerator LightEvent()
    {
        yield return new WaitForSeconds(5f);
        mat.color = Color.green;
        obj.SetActive(false);
        yield return new WaitForSeconds(5f);
        mat.color = Color.red;
        obj.SetActive(true);

        StartCoroutine("LightEvent");


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("End"))
        {
            SceneManager.LoadScene(1);
        }
        if (other.CompareTag("Finish"))
        {
            if (obj1.activeInHierarchy)
            {
                obj1.SetActive(false);
                obj2.SetActive(true);

            }
            else
            {
                obj1.SetActive(true);
                obj2.SetActive(false);
            }
            i++;
            tex.text = i.ToString();
            if (i >= 5)
            {   
                SceneManager.LoadScene(2);

            }
        }
    }


    void Update()
    {
        
    }
}
