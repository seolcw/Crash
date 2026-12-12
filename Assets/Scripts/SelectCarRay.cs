using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectCarRay : MonoBehaviour
{
    Ray ray;

    public TextMeshProUGUI selectedCarUI;
    public GameObject selectUI;
    public Camera cam;
    public static GameObject selectedCar;

    void Start()
    {
        selectUI.SetActive(false);
    }

    void Update()
    {
        //if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        //{
        //    Touch touch = Input.GetTouch(0);

        //    RaycastHit hit;
        //    ray = cam.ScreenPointToRay(touch.position);
        

        if (Input.GetMouseButton(0)) {
            
            RaycastHit hit;
            ray = cam.ScreenPointToRay(Input.mousePosition);
            // 나중에 터치로 바꾸기

            if (Physics.Raycast(ray, out hit))
            {
                if(hit.collider.gameObject.name == "Plane")
                {
                    return;
                }
                else // 차 선택시 
                {
                    selectedCar = hit.collider.gameObject;
                    selectedCarUI.text = selectedCar.name + "을 선택했습니다";
                    selectUI.SetActive(true);

                    PlayerPrefs.SetString("SelectedCarName", selectedCar.name);
                    PlayerPrefs.Save();

                    Invoke("GameSceneLoadWait", 3f);
                }
            }
        }
        
    }


    void GameSceneLoadWait()
    {
        SceneManager.LoadScene("GameScene");
    }
}
