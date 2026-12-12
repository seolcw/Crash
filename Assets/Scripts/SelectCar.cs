using UnityEngine;

public class SelectCar : MonoBehaviour
{
    public float speed = 50.0f;

    void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}
