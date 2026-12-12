using UnityEngine;

public class Fortitle : MonoBehaviour
{
    public float speed1 = 400;

    void Update()
    {
        transform.Rotate(speed1 * Time.deltaTime, speed1 * Time.deltaTime, speed1 * Time.deltaTime);
    }
}
