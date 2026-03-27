using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class VehicleMovement : MonoBehaviour
{
    [Header("Wheel Transform Meshes:")]
    [SerializeField] private Transform fRWheelMesh;
    [SerializeField] private Transform fLWheelMesh;
    [SerializeField] private Transform rRWheelMesh;
    [SerializeField] private Transform rLWheelMesh;

    [Header("Wheel Colliders:")]
    [SerializeField] private WheelCollider fRWheelCollider;
    [SerializeField] private WheelCollider fLWheelCollider;
    [SerializeField] private WheelCollider rRWheelCollider;
    [SerializeField] private WheelCollider rLWheelCollider;

    [Header("Vehicle Mechanincs (values are per wheel):")]
    [SerializeField] float motorForce = 2000f;
    [SerializeField] float brakeForce = 1000f;
    [SerializeField] float maxSteerAngle = 30f;

    [Header("Vehicle Settings:")]
    [SerializeField] float hLIntensity = 0f;
    [SerializeField] float hBLIntensity = 0f;
    [SerializeField] float tLIntensity = 0f;
    [SerializeField] float lOIntensity = 0f;

    private float horizontalInput;
    private float verticalInput;
    private float currentSteeAngle;
    private float currentBrakeForce;
    private bool isHandbraking;
    private EngineAndElectricity myEAE;
    private AudioManager myAudioManager;
    private VehicleDrivingConfig myVDC;

    private void Start()
    {
        myEAE = GetComponent<EngineAndElectricity>();
        myVDC = GetComponent<VehicleDrivingConfig>();
        myAudioManager = FindFirstObjectByType<AudioManager>();
        myEAE.SetLightColorBack();
    }
    private void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
    }
    private void Update()
    {
        GetInput();
        StartEngine();
        LightsHandler();
        ReflectorsHandler();
        ELHandler();
    }
    private void LateUpdate()
    {
        UpdateWheels();
    }

    private void GetInput()
    {
        if (myEAE.ReturnEngineState() == true)
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
            isHandbraking = Input.GetKey(KeyCode.Space);
        }
        else return;
    }

    private void HandleMotor()
    {
        if (!myVDC.ActivateDiffLock())
        {
            rRWheelCollider.motorTorque = motorForce * verticalInput;
            rLWheelCollider.motorTorque = motorForce * verticalInput;
        }
        else
        {
            fRWheelCollider.motorTorque = motorForce * verticalInput;
            fLWheelCollider.motorTorque = motorForce * verticalInput;
            rRWheelCollider.motorTorque = motorForce * verticalInput;
            rLWheelCollider.motorTorque = motorForce * verticalInput;
        }
        currentBrakeForce = isHandbraking ? brakeForce : 0f;
        ApplyBraking();
    }

    private void ApplyBraking()
    {
        rRWheelCollider.brakeTorque = currentBrakeForce;
        rLWheelCollider.brakeTorque = currentBrakeForce;
        fRWheelCollider.brakeTorque = currentBrakeForce;
        fLWheelCollider.brakeTorque = currentBrakeForce;
    }

    private void HandleSteering()
    {
        currentSteeAngle = maxSteerAngle;
        float steerWithThisAngle;
        if (!myVDC.ActivateCrabSteering())
        {
            steerWithThisAngle = currentSteeAngle * horizontalInput;
            fRWheelCollider.steerAngle = steerWithThisAngle;
            fLWheelCollider.steerAngle = steerWithThisAngle;
        }
        else
        {
            steerWithThisAngle = (float) (0.5 * currentSteeAngle * horizontalInput);
            fRWheelCollider.steerAngle = steerWithThisAngle;
            fLWheelCollider.steerAngle = steerWithThisAngle;
            rRWheelCollider.steerAngle = steerWithThisAngle;
            rLWheelCollider.steerAngle = steerWithThisAngle;
        }

    }

    private void UpdateSingleWheel(WheelCollider wheelcollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelcollider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }

    private void UpdateWheels()
    {
        UpdateSingleWheel(fRWheelCollider, fRWheelMesh);
        UpdateSingleWheel(fLWheelCollider, fLWheelMesh);
        UpdateSingleWheel(rRWheelCollider, rRWheelMesh);
        UpdateSingleWheel(rLWheelCollider, rLWheelMesh);
    }

    private void StartEngine()
    {
        if (Input.GetKeyDown(KeyCode.E) && Input.GetKey(KeyCode.LeftShift)
            && Input.GetKey(KeyCode.Space))
        {
            myEAE.EngineOnOff();
            myAudioManager.PlayEngineStartSound();
        }
    }

    private void LightsHandler()
    {
        if (myVDC.EngageLights())
        {
            if (myVDC.EngageHighBeam())
            {
                myEAE.SetLights(hBLIntensity, tLIntensity);
                CheckBackingUpLights();
            }
            else
            {
                myEAE.SetLights(hLIntensity, tLIntensity);
                CheckBackingUpLights();
            }
        }
        else
        {
            myEAE.SetLights(lOIntensity, lOIntensity);
            myVDC.HighBeamSetter(false);
        }
    }

    private void CheckBackingUpLights()
    {
        if (verticalInput < 0)
        {
            myEAE.SetLightColor();
        }
        else
        {
            myEAE.SetLightColorBack();
        }
    }

    private void ReflectorsHandler()
    {
        myVDC.EngageRightReflectors();
        myVDC.EngageLeftReflectors();
        myVDC.EngageBothReflectors();

        if (myVDC.ReturnRRS())
        {
            myEAE.RightReflectorsOn();
        }
        else if (myVDC.ReturnLRS())
        {
            myEAE.LeftReflectorsOn();
        }
        if (myVDC.ReturnBRS())
        {
            myEAE.BothReflectorsOn();
        }
    }

    private void ELHandler()
    {
        if (!myVDC.EnterExtraLightsMode()) return;

        if (Input.GetKeyDown(KeyCode.Keypad8)) { myVDC.SetSelectedEL(8); }
        else if (Input.GetKeyDown(KeyCode.Keypad9)) { myVDC.SetSelectedEL(9); }
        else if (Input.GetKeyDown(KeyCode.Keypad5)) { myVDC.SetSelectedEL(5); }
        else if (Input.GetKeyDown(KeyCode.Keypad6)) { myVDC.SetSelectedEL(6); }
        else if (Input.GetKeyDown(KeyCode.Keypad2)) { myVDC.SetSelectedEL(2); }
        else if (Input.GetKeyDown(KeyCode.Keypad3)) { myVDC.SetSelectedEL(3); }

        if (myVDC.GetSelectedEL() != -1 && Input.GetKeyDown(KeyCode.Keypad0))
            myEAE.ELSwitch();

        if (myVDC.GetSelectedEL() != -1 && Input.GetKeyDown(KeyCode.K))
            myEAE.ELSwitchStrobe();
    }
}