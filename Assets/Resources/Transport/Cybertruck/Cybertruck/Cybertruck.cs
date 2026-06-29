/**
 Drive a Cybertruck using Unity WheelColliders

 Written 2020-08-03 by @TeigRolle for Nexus Aurora Virtual Space Explorers.

*/
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Source.Controls;
using UnityEngine;

public class Cybertruck : MonoBehaviour, IVehicleMotionScheme
{
    [SerializeField] private SteeringWheel _steeringWheel = default;
    [SerializeField] private Vector3 _centerOfMassOffset = default;    
    [SerializeField] private  float _torque = default;
    [SerializeField] private float _steeringAngle = default;
    [SerializeField] private float _rollingBrakeTorque = default;
    
    public Transform PlayerSeatTransform = default;
    private Rigidbody rb;
    
    // Original state for reset
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    
    // Proximity and interaction
    private bool _isPlayerNear = false;
    private GameObject _nearbyPlayer = null;
    private Light[] _vehicleLights;
    private Color[] _originalLightColors;
    
    [SerializeField] private AxleInfo[] _axleInfos = default;
    
    public bool IsDriving { get; private set; }

    private GameObject _currentDriver;
    
    private void Start()
    {
        rb=GetComponent<Rigidbody>();
        rb.centerOfMass +=_centerOfMassOffset;

        _originalPosition = transform.position;
        _originalRotation = transform.rotation;

        // Grab all lights to change color on proximity
        _vehicleLights = GetComponentsInChildren<Light>();
        _originalLightColors = new Color[_vehicleLights.Length];
        for(int i = 0; i < _vehicleLights.Length; i++) {
            _originalLightColors[i] = _vehicleLights[i].color;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Mobile") {
            _isPlayerNear = true;
            _nearbyPlayer = other.gameObject;
            
            // Change lights to indicate recognition
            foreach(var l in _vehicleLights) {
                l.color = Color.cyan;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Mobile") {
            _isPlayerNear = false;
            _nearbyPlayer = null;

            // Revert lights
            for(int i = 0; i < _vehicleLights.Length; i++) {
                _vehicleLights[i].color = _originalLightColors[i];
            }
        }
    }

    private void StartDriving(GameObject driverObject)
    {
        StopBraking();
        _currentDriver = driverObject;
        _currentDriver.transform.SetParent(PlayerSeatTransform);
        _currentDriver.transform.localPosition = Vector3.zero;
        _currentDriver.GetComponent<PcControlScheme>().PushVehicle(this);

        if (_steeringWheel != null) {
            _steeringWheel.enabled = true;
        }
    }

    private void StopDriving()
    {
        StartBraking(_rollingBrakeTorque);
        _currentDriver.transform.SetParent(null);
        // Stops the player from shooting into the sky
        _currentDriver.GetComponent<Rigidbody>().linearVelocity = gameObject.GetComponent<Rigidbody>().linearVelocity; // Vector3.zero;
        _currentDriver.GetComponent<PcControlScheme>().PopVehicle();
        _currentDriver = null;

        if (_steeringWheel != null) {
            _steeringWheel.enabled = false;
        }
    }

    // Halt the vehicle suddenly
    void HaltVehicle() {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        StartBraking(1000000f); // Apply massive brakes
    }

    void Update()
    {
        // Enter / Exit vehicle
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (_currentDriver != null) {
                StopDriving();
            } else if (_isPlayerNear && _nearbyPlayer != null) {
                StartDriving(_nearbyPlayer);
            }
        }

        // Reset to original position
        if (Input.GetKeyDown(KeyCode.O))
        {
            HaltVehicle();
            transform.position = _originalPosition;
            transform.rotation = _originalRotation;

            if (_currentDriver != null) {
                // Keep player in the seat after teleport
                _currentDriver.transform.position = PlayerSeatTransform.position;
                // Reset player velocity so they don't fly out
                Rigidbody playerRB = _currentDriver.GetComponent<Rigidbody>();
                if (playerRB != null) {
                    playerRB.linearVelocity = Vector3.zero;
                    playerRB.angularVelocity = Vector3.zero;
                }
            }
        }
    }

    private void StartBraking(float BrakingTorque)
    {
        foreach (AxleInfo axleInfo in _axleInfos) {
            axleInfo.leftWheel.brakeTorque = BrakingTorque;
            axleInfo.rightWheel.brakeTorque = BrakingTorque;
        }
    }

    private void StopBraking()
    {
        foreach (AxleInfo axleInfo in _axleInfos) {
            axleInfo.leftWheel.brakeTorque = 0;
            axleInfo.rightWheel.brakeTorque = 0;
        }
    }

    public void VehicleUpdate(ref UserInput ui, Transform playerTransform, Transform cameraTransform)
    {
        if (PlayerSeatTransform.up.y<0.0) {
            StopDriving();
        }
        
        ui.pitch=Mathf.Clamp(ui.pitch,-110.0f,+30.0f); // don't let head spin backwards

        /*
        
         */
        
        playerTransform.position = PlayerSeatTransform.position;
        playerTransform.forward = -transform.right;
        // Pitch applies only to the camera
        cameraTransform.localRotation = Quaternion.Euler(ui.pitch, 90f, 0f);
        // We yaw the entire player
        playerTransform.localRotation = Quaternion.Euler(0.0f, ui.yaw-90f, 0f);
    }

    // The following Code was stolen from https://docs.unity3d.com/Manual/class-WheelCollider.html
    [System.Serializable]
    public class AxleInfo
    {
        public WheelCollider leftWheel;
        public WheelCollider rightWheel;
        public bool motor;
        public bool steering;
    }

    public void ApplyLocalPositionToVisuals(WheelCollider collider)
    {
        if (collider.transform.childCount == 0) {
            return;
        }

        Transform visualWheel = collider.transform.GetChild(0);

        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        Vector3 wheelPos=visualWheel.transform.position;
        wheelPos.y = position.y; // track vertical position (suspension)
        visualWheel.transform.position = wheelPos;
        
        visualWheel.transform.rotation = rotation;

        // Need to do this otherwise the wheels will have the wrong rotation.
        visualWheel.Rotate(-90, 0, -90);
    }

    public void VehicleFixedUpdate(ref UserInput ui, Transform playerTransform, Transform cameraTransform)
    {
        // X for sudden stop
        if (Input.GetKey(KeyCode.X)) {
            HaltVehicle();
            return; // Skip applying motor forces
        }

        float motor = _torque * ui.move.x; // Input.GetAxis("Vertical");
        if (ui.sprint) motor*=3.0f; 
        
        bool brake = ui.action; // press F or click mouse to brake
        if (motor*Vector3.Dot(rb.linearVelocity,transform.forward)<0.0) 
        { // We're rolling the opposite direction the user asked the motor to turn
            brake=true; 
        }
        
        if (brake) StartBraking(_rollingBrakeTorque);
        else StopBraking();
        
        float steering = _steeringAngle * -ui.move.z; // Input.GetAxis("Horizontal");

        foreach (AxleInfo axleInfo in _axleInfos) {
            if (axleInfo.steering) {
                axleInfo.leftWheel.steerAngle = steering;
                axleInfo.rightWheel.steerAngle = steering;
            }

            if (axleInfo.motor) {
                axleInfo.leftWheel.motorTorque = motor;
                axleInfo.rightWheel.motorTorque = motor;
            }

            ApplyLocalPositionToVisuals(axleInfo.leftWheel);
            ApplyLocalPositionToVisuals(axleInfo.rightWheel);
        }
    }
}
