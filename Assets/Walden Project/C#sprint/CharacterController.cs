using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 5f;

    private Transform camTransform;

    void Start()
    {
        // 获取角色子物体中的相机（因为相机是角色的子物体）
        Camera cam = GetComponentInChildren<Camera>();
        if (cam != null)
            camTransform = cam.transform;
        else
            Debug.LogError("未找到子相机！请确保相机是角色的子物体，并挂载了 MouseLook 脚本。");
    }

    void Update()
    {
        if (camTransform == null) return;

        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S

        // 获取相机的水平前向和右向（忽略 Y 轴，保证在地面移动）
        Vector3 forward = camTransform.forward;
        Vector3 right = camTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // 移动方向 = 前向 * W/S + 右向 * A/D
        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;

        // 只有当有输入时才移动（避免零向量移动）
        if (moveDirection.magnitude > 0.01f)
        {
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
        }
    }

}