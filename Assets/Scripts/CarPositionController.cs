using UnityEngine;

public class CarPositionController : MonoBehaviour
{
    GameObject startPos;
    void Start()
    {
        startPos = GameObject.Find("StartPoint");
        if(startPos != null)
        {
            transform.position = startPos.transform.position;
            transform.rotation = Quaternion.Euler(0, 15, 0);
        }
        else
        {
            Debug.Log("스타트 포인트 지정 안됨");
        }
    }

    void Update()
    {
        
    }
}
