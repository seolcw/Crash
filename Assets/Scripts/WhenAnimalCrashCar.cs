using System.Collections;
using UnityEngine;

public class WhenAnimalCrashCar : MonoBehaviour
{
    AudioSource sound;
    AudioClip clip;

    Rigidbody animalRb;
    float autoDestroy_y = -20.0f;
    public Vector3 crashVelocityOffset = new Vector3(0, 2, 0);
    public float destroyTimeDelay = 3.0f;
   

    void Start()
    {
        sound = GetComponent<AudioSource>();
        clip = sound.clip;
      animalRb = GetComponent<Rigidbody>();  
    }

    void Update()
    {
        if (transform.position.y < autoDestroy_y)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Car"))
        {
            sound.PlayOneShot(clip);

            GameManager.gameManagerInstance.AddAnimalHit();

            Transform carPos = collision.transform;
            Vector3 velocity = (transform.position - carPos.position).normalized;

            animalRb.AddForce((velocity+ crashVelocityOffset) * 10, ForceMode.VelocityChange);
            Debug.Log("힘 방향: " + (velocity + crashVelocityOffset) * 10);
            // 충돌하자마자 차량 밑으로 깔리는 버그 존재
            // 충돌하자마자 isTrigger로 변경하고 몇초뒤에 사라지게 만들기
            Destroy(gameObject, destroyTimeDelay);
        }
        else
        {
            return;
        }
        
    }   
}
