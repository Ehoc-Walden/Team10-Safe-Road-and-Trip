using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class yellowBox : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            Debug.Log("Player");
            FindObjectOfType<Win>(true).gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
