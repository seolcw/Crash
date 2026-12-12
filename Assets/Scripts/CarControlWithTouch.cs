using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CarControlWithTouch : MonoBehaviour
{
    public Button accelButton;
    public Button brakeButton;
    public Button rightButton;
    public Button leftButton;

    CarController car;
    void Start()
    {
        StartCoroutine(WaitAndFindCar());
    }

    IEnumerator WaitAndFindCar()
    {
        float t = 0;

        while(car == null && t < 3f)
        {
            GameObject carObj = GameObject.FindWithTag("Car");
            if(carObj != null)
            {
                car = carObj.GetComponent<CarController>();
                accelButton.onClick.AddListener(car.AccelTouch);
                brakeButton.onClick.AddListener(car.BrakeTouch);
                rightButton.onClick.AddListener(car.RightTouch);
                leftButton.onClick.AddListener(car.LeftTouch);

                Debug.Log("버튼 연결");
                yield break;
            }
            t += 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
        Debug.Log("버튼 찾지 못함");
    }
}
