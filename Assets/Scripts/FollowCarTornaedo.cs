using UnityEngine;

public class FollowCarTornaedo : MonoBehaviour
{
    GameObject car;
    public float speed = 15f;
    public float speedIncreaseRate = 1.0f;

    void Start()
    {
        Invoke("FindCar", 0.3f);
    }

    void Update()
    {
        if (car == null)
        {
            Debug.Log("차 못찾음");
            return;
        }
        speed += Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, car.transform.position, speed * Time.deltaTime);
    }
    void FindCar()
    {
        car = GameObject.FindWithTag("Car");
        if (car != null)
        {
            Debug.Log("차 찾음: " + car.name);
        }
    }

}
