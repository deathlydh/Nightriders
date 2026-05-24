using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarEngine : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("Drag the CarConfigSO for this specific car here")]
    public CarConfigSO config;
    public FloatVariable carSpeedVariable;
    
    private CarInputHandler inputHandler;

    [Header("Wheels")]
    public WheelCollider frontLeftCollider, frontRightCollider, rearLeftCollider, rearRightCollider;
    public GameObject frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    private Rigidbody rb;
    private CarDriftController driftController;
    private float currentSpeedKMH;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        inputHandler = GetComponent<CarInputHandler>();
        driftController = GetComponent<CarDriftController>();
        
        // Custom center of mass helps with arcade physics
        rb.centerOfMass = new Vector3(0, -0.5f, 0); 
        
        if (inputHandler == null) Debug.LogError("CarEngine: CarInputHandler not found on " + name);
        if (config == null) Debug.LogError("CarEngine: Config not assigned on " + name);
    }

    void Update()
    {
        AnimateWheels();
    }

    void FixedUpdate()
    {
        CalculateSpeed();
        HandleMotor();
        HandleSteering();
        ApplyArcadeFriction();
        ApplyArcadeRotation(); // New: direct torque assistance
    }

    private void CalculateSpeed()
    {
        // 2*pi*r * rpm * 60 / 1000 => speed in km/h
        currentSpeedKMH = (2 * Mathf.PI * frontLeftCollider.radius * frontLeftCollider.rpm * 60) / 1000f;
        
        if (carSpeedVariable != null) 
        {
            carSpeedVariable.SetValue(Mathf.Abs(currentSpeedKMH));
        }
    }

    private void HandleMotor()
    {
        float currentMaxSpeed = inputHandler.Throttle >= 0 ? config.maxSpeed : config.maxReverseSpeed;
        
        if (Mathf.Abs(currentSpeedKMH) < currentMaxSpeed)
        {
            float boostForce = inputHandler.IsBoosting ? config.boostMultiplier : 1f;
            // Increased multiplier from 100f to 1000f for "snappy" arcade acceleration
            float torque = config.accelerationMultiplier * 1000f * inputHandler.Throttle * boostForce;

            frontLeftCollider.motorTorque = torque;
            frontRightCollider.motorTorque = torque;
            rearLeftCollider.motorTorque = torque;
            rearRightCollider.motorTorque = torque;
            
            // Clear brakes if we are applying throttle
            ApplyBrakes(0);
        }
        else
        {
            // Stop applying torque
            frontLeftCollider.motorTorque = 0;
            frontRightCollider.motorTorque = 0;
            rearLeftCollider.motorTorque = 0;
            rearRightCollider.motorTorque = 0;
        }

        // Arcade Deceleration: Brake hard if no throttle is applied
        if (Mathf.Abs(inputHandler.Throttle) < 0.05f && Mathf.Abs(currentSpeedKMH) > 1f)
        {
            // Use config.brakeForce directly for fast stopping, multiplied by a factor
            ApplyBrakes(config.brakeForce * config.decelerationMultiplier * 2f); 
            
            // Physical drag to ensure it stops "snappy"
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.fixedDeltaTime * config.decelerationMultiplier);
        }
        
        // Active braking
        if (Vector3.Dot(rb.linearVelocity, transform.forward) > 1f && inputHandler.Throttle < -0.1f)
        {
            ApplyBrakes(config.brakeForce);
        }
        else if (Vector3.Dot(rb.linearVelocity, transform.forward) < -1f && inputHandler.Throttle > 0.1f)
        {
            ApplyBrakes(config.brakeForce);
        }
    }

    private void HandleSteering()
    {
        float steeringInput = inputHandler.Steering;
        float targetAngle = steeringInput * config.maxSteeringAngle;
        
        // Steering Assistance (Counter-steering)
        // If we are moving and have some slip angle, help the user with counter-steering
        if (Mathf.Abs(currentSpeedKMH) > 5f && config.steeringAssistance > 0)
        {
            Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
            if (localVelocity.z > 1.0f) // Only Assist while moving forward
            {
                float slipAngle = Mathf.Atan2(localVelocity.x, localVelocity.z) * Mathf.Rad2Deg;
                // If user is not steering into the skid, assist them
                // This is a simplified arcade counter-steer logic
                targetAngle += slipAngle * config.steeringAssistance;
            }
        }

        targetAngle = Mathf.Clamp(targetAngle, -config.maxSteeringAngle, config.maxSteeringAngle);

        // Front wheels steering
        frontLeftCollider.steerAngle = Mathf.Lerp(frontLeftCollider.steerAngle, targetAngle, config.steeringSpeed * Time.fixedDeltaTime * 10f);
        frontRightCollider.steerAngle = Mathf.Lerp(frontRightCollider.steerAngle, targetAngle, config.steeringSpeed * Time.fixedDeltaTime * 10f);
    }

    public void ApplyBrakes(float force)
    {
        frontLeftCollider.brakeTorque = force;
        frontRightCollider.brakeTorque = force;
        rearLeftCollider.brakeTorque = force;
        rearRightCollider.brakeTorque = force;
    }

    private void ApplyArcadeFriction()
    {
        // Add extra gravity for a heavy arcade feel
        rb.AddForce(Physics.gravity * (config.customGravityMultiplier - 1f) * rb.mass, ForceMode.Force);

        bool isDrifting = driftController != null && driftController.IsDrifting;
        float steeringInput = Mathf.Abs(inputHandler.Steering);
        
        // Dynamic grip: sticky when straight, slippery when steering hard/drifting
        float currentGrip = isDrifting ? 0 : config.lateralGripForce * (1f - (steeringInput * 0.5f));

        if (currentGrip > 0 && Mathf.Abs(currentSpeedKMH) > 2f)
        {
            Vector3 sideVelocity = transform.right * Vector3.Dot(rb.linearVelocity, transform.right);
            rb.AddForce(-sideVelocity * currentGrip * rb.mass, ForceMode.Force);
        }
    }

    private void ApplyArcadeRotation()
    {
        float steeringInput = inputHandler.Steering;
        bool isDrifting = driftController != null && driftController.IsDrifting;
        
        // 1. Direct Steering Torque (snappy rotation even without gas)
        // Multiplied by speed factor so it's not too crazy at standstill
        float speedFactor = Mathf.Clamp01(rb.linearVelocity.magnitude / 5f);
        float rotationTorque = steeringInput * config.steeringTorque * speedFactor * rb.mass;
        rb.AddTorque(Vector3.up * rotationTorque, ForceMode.Force);

        // 2. Stability Assist (ESP)
        // If we are spinning too fast without intent, damp the rotation
        float currentAngularVel = rb.angularVelocity.y;
        if (Mathf.Abs(currentAngularVel) > 0.1f)
        {
            // If turning away from intent OR over-rotating
            bool isOverRotating = Mathf.Abs(currentAngularVel) > config.maxAngularVelocity;
            bool isCounterSteering = Mathf.Sign(currentAngularVel) != Mathf.Sign(steeringInput);

            if (isOverRotating || (isCounterSteering && !isDrifting))
            {
                float dampingForce = isOverRotating ? config.stabilityAssist * 2f : config.stabilityAssist;
                rb.AddTorque(Vector3.up * -currentAngularVel * dampingForce * rb.mass, ForceMode.Force);
            }
        }

        // 3. Hard Angular Limit
        if (Mathf.Abs(rb.angularVelocity.y) > config.maxAngularVelocity * 1.5f)
        {
            Vector3 limitedAV = rb.angularVelocity;
            limitedAV.y = Mathf.Sign(rb.angularVelocity.y) * config.maxAngularVelocity * 1.5f;
            rb.angularVelocity = limitedAV;
        }
    }

    private void AnimateWheels()
    {
        SyncMesh(frontLeftCollider, frontLeftMesh);
        SyncMesh(frontRightCollider, frontRightMesh);
        SyncMesh(rearLeftCollider, rearLeftMesh);
        SyncMesh(rearRightCollider, rearRightMesh);
    }

    private void SyncMesh(WheelCollider collider, GameObject mesh)
    {
        if (collider == null || mesh == null) return;
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        mesh.transform.position = pos;
        mesh.transform.rotation = rot;
    }
}
