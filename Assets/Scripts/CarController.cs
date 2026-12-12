using System;
using System.Collections.Generic;
using UnityEngine;
using static CarController;

public class CarController : MonoBehaviour
{
    public enum ControlMode 
    {   
        Keyboard,
        Buttons
    }
    public enum Axel
    {
        Front,
        Rear
    }

    [Serializable]
    public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public GameObject wheelEffectObj;
        public Axel axel;
    }

    public ControlMode control;

    public float maxAcceleration = 30.0f;
    public float brakeAcceleration = 50.0f;

    public float turnSensitivity = 1.0f;
    public float maxSteerAngle = 30.0f;

    public float rotateSpeed = 100.0f;

    public Vector3 _centerOfMass;

    public List<Wheel> wheels;


    float moveInput;
    float steerInput;

   

    Rigidbody carRb;

    void Start()
    { 

        carRb = GetComponent<Rigidbody>();
        carRb.centerOfMass = _centerOfMass;
    }

    void Update()
    {
        GetInput();
        AnimationWheel();
        WheelEffects();

        if(transform.position.y >= 60)
        {
            GameManager.gameManagerInstance.ActivateEndButton();
        }
    }
    void LateUpdate()
    {
        Move();
        Steer();
        Brake();
    }


    // 자동차 엑셀, 브레이크, 시티어링
    public void AccelTouch()
    {
        moveInput = 1;
    }
    public void BrakeTouch()
    {
        moveInput = -1;
    }
    public void RightTouch()
    {
        steerInput = 1;
    }
    public void LeftTouch()
    {
        steerInput = -1;
    }


    // 연결 실패
    public void MoveInput(float input)
    {
        moveInput = input;
    }

    public void SteerInput(float input)
    {
        steerInput = input;
    }
    void GetInput()
    {
        if(control == ControlMode.Keyboard)
        {
            moveInput = Input.GetAxis("Vertical");
            steerInput = Input.GetAxis("Horizontal");
        }
    }

    void Move()
    {
        foreach(var wheel in wheels)
        {
            wheel.wheelCollider.motorTorque = moveInput * 600 *maxAcceleration * Time.deltaTime;
        }
    }

    void Brake()
    {
        if(Input.GetKey(KeyCode.Space))
        {
            foreach(var wheel in wheels)
            {
                wheel.wheelCollider.brakeTorque = 300 * brakeAcceleration * Time.deltaTime;
            }
        }
        else
        {
            {
                foreach(var wheel in wheels)
                {
                    wheel.wheelCollider.brakeTorque = 0;
                }
            }
        }
    }

    void Steer()
    {
        foreach(var wheel in wheels)
        {
            if(wheel.axel == Axel.Front)
            {
                var _steerAngle = steerInput * turnSensitivity * maxSteerAngle;
                wheel.wheelCollider.steerAngle = Mathf.Lerp(wheel.wheelCollider.steerAngle, _steerAngle, 0.6f);
            }
        }
    }

    void AnimationWheel()
    {
        foreach(var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.wheelCollider.GetWorldPose(out pos, out rot);
            wheel.wheelModel.transform.position = pos;
            wheel.wheelModel.transform.rotation = rot;
        }
    }

    void WheelEffects()
    {
        foreach(var wheel in wheels)
        {
            if (Input.GetKey(KeyCode.Space) && wheel.axel == Axel.Rear)
            {
                wheel.wheelEffectObj.GetComponentInChildren<TrailRenderer>().emitting = true;
            }
            else
            {
                wheel.wheelEffectObj.GetComponentInChildren<TrailRenderer>().emitting = false;
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "Tornaedo")
        {
            Debug.Log("충돌");
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0f);
            carRb.AddForce(Vector3.up * 10000);
        }
        else
        {
            return;
        }
    }
}
