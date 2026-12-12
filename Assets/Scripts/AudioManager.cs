using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager audioManager;
    // 싱글톤으로 같은 씬 반복시 중복 생성 방지

    void Awake()
    {
        if (audioManager == null)
        {
            audioManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            Destroy(this.gameObject);
        }
    }
}
