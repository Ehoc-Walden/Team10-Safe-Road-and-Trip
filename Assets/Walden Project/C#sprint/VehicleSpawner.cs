using UnityEngine;
using UnityEngine.EventSystems;

public class VehicleSpawner : MonoBehaviour
{
    [Header("生成配置")]
    public GameObject vehiclePrefab;    // 车辆预制体（需挂载VehicleMovement）
    public float spawnInterval = 5f;    // 生成间隔（秒）
    public Transform spawnPoint;        // 生成点（马路起点）
    public Transform endPoint;          // 销毁点（马路终点）
    public float vehicleSpeed = 10f;    // 车辆移动速度
    public Transform[] pos;
    void Start()
    {
        // 安全检查
        if (vehiclePrefab == null)
        {
            Debug.LogError("未指定车辆预制体！");
            return;
        }
        if (spawnPoint == null || endPoint == null)
        {
            Debug.LogError("未指定生成点或销毁点！");
            return;
        }
        // 开始循环生成（首次立即生成，之后每5秒一次）
        InvokeRepeating("SpawnVehicle", 0f, spawnInterval);
    }

    void SpawnVehicle()
    {
        // 实例化车辆
        int index = Random.Range(0, pos.Length);
        GameObject vehicle = Instantiate(vehiclePrefab, pos[index].position, Quaternion.identity);
        CarMovement movement = vehicle.GetComponent<CarMovement>();

        if (movement == null)
        {
            Debug.LogError("车辆预制体缺少VehicleMovement组件！");
            Destroy(vehicle);
            return;
        }

     
    }

    void OnDestroy()
    {
        // 停止生成循环（防止脚本被销毁后仍调用）
        CancelInvoke();
    }
}