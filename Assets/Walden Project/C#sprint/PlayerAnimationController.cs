using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("动画设置")]
    public Animator animator;               // 角色的 Animator 组件
    public string runBoolParam = "isRunning"; // Animator 中的布尔参数名

    [Header("输入灵敏度")]
    public float inputThreshold = 0.01f;    // 输入值小于此阈值视为无输入

    private void Start()
    {
        // 如果没有手动指定 Animator，尝试自动获取
        if (animator == null)
            animator = GetComponent<Animator>();
        
        if (animator == null)
            Debug.LogError("PlayerAnimationController: 未找到 Animator 组件！请将 Animator 拖拽到脚本上。");
    }

    private void Update()
    {
        if (animator == null) return;

        // 获取水平（A/D）和垂直（W/S）输入
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 判断是否有有效输入（绝对值超过阈值）
        bool isMoving = Mathf.Abs(horizontal) > inputThreshold || Mathf.Abs(vertical) > inputThreshold;

        // 设置动画布尔参数
        animator.SetBool(runBoolParam, isMoving);
    }
}