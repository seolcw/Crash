using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManagerInstance;

    public TextMeshProUGUI coinUI;
    public TextMeshProUGUI animalHitUI;
    public TextMeshProUGUI totalScoreUI;
    public GameObject explainUI;
    public GameObject restartButton;
    public GameObject quitButton;
    public GameObject gameoverText;
    public GameObject gameScoreText;

    public GameObject truck;
    public GameObject muscleCar;
    public GameObject oldCar;

    public Transform spawnPos;

    int coinCount;
    int animalHitCount;
    int totalScore;
    int bestScore;

    void Awake()
    {
        gameManagerInstance = this;   
        Time.timeScale = 1.0f;

    }
    void Start()
    {
        restartButton.SetActive(false);
        quitButton.SetActive(false);
        gameoverText.SetActive(false);
        gameScoreText.SetActive(false);

        string name = PlayerPrefs.GetString("SelectedCarName");
        SpawnCar(name);

        coinCount = 0;
        animalHitCount = 0;
        bestScore = PlayerPrefs.GetInt("BestScore", 0);

        Invoke("CloseExplanation", 3f);

    }

    void Update()
    {
        totalScore = coinCount * 100 + animalHitCount * 10;

        coinUI.text = "Coin : " + coinCount.ToString();
        animalHitUI.text = "Animal : " + animalHitCount.ToString();
        totalScoreUI.text = "Total Score : " + totalScore.ToString() + " Best Score : " + bestScore.ToString();
    }


    public int GetCoin()
    {
        return coinCount;
    }

    public void SetCoin(int cnt) { coinCount += cnt; }
    public void AddCoin() { SetCoin(1); }


    public int GetAnimalHit()
    {
        return animalHitCount;
    }

    public void SetAnimalHit(int cnt)
    {
        animalHitCount += cnt;
    }

    
    public void AddAnimalHit()
    {
        SetAnimalHit(1);
    }

    void CloseExplanation()
    {
        explainUI.SetActive(false);
    }

    public void ActivateEndButton()
    {
        restartButton.SetActive(true);
        quitButton.SetActive(true);
        gameoverText.SetActive(true);
        gameScoreText.SetActive(true);
        Time.timeScale = 0;

        if(totalScore > bestScore)
        {
            bestScore = totalScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
    }

    public void RestartGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void EndGame()
    {
        Debug.Log("게임종료");
        Application.Quit();
    }

    void SpawnCar(string carName)
    {
        if(carName == "Truck")
        {
            Instantiate(truck, spawnPos.position, spawnPos.rotation);
        }
        else if(carName == "OldCar")
        {
            Instantiate(oldCar, spawnPos.position, spawnPos.rotation);

        }
        else if(carName == "MuscleCar")
        {
            Instantiate(muscleCar, spawnPos.position, spawnPos.rotation);

        }
        else
        {
            Debug.Log("자동차 이름 저장 안됨");
        }
    }

}
