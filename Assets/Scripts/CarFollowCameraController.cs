using UnityEngine;

public class CarFollowCameraController : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 1.7f, -5.0f);
    
    Transform car;

    void Start()
    {
        car = GetComponentInParent<Transform>();
    }

    void Update()
    {
        Vector3 targetPos = car.transform.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime);
    }
}
