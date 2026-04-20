using UnityEngine;

public class CarMovement : MonoBehaviour
{
    public float baseSpeed = 75f;      // 基础速度


    private float actualSpeed;

   
    public Material[] colos;
    public MeshRenderer MeshRenderer;

 

    void Start()
    {
       
        // 生成随机速度（避免负数）
        int index = Random.Range(0, colos.Length);
        actualSpeed = Mathf.Max(0.5f, baseSpeed );
        MeshRenderer.sharedMaterial = colos[index];

    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            Debug.Log("Player");
            FindObjectOfType<Restart>(true).gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
    }
    void Update()
    {
        // 沿 Z 轴负方向移动（可根据场景方向调整）
        transform.Translate(Vector3.back * actualSpeed * Time.deltaTime);
    }
}