using UnityEngine;

public class CoinController : MonoBehaviour
{
    AudioSource source;
    AudioClip clip;

    float rotateSpeed = 50.0f;
    void Start()
    {
        source = GetComponent<AudioSource>();
        clip = source.clip;
        transform.rotation = Quaternion.Euler(0, 0, 90.0f);
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, 1, 0) * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Car")) {
            source.PlayOneShot(clip);
            GameManager.gameManagerInstance.AddCoin();
            gameObject.GetComponent<Renderer>().enabled = false;
            Destroy(gameObject, 1f);

        }
    }
}
