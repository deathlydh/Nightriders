using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarEngine : MonoBehaviour
{
    [Header("Dependencies")]
    public CarConfigSO config;
    public CarInputHandler inputHandler;
    public FloatVariable carSpeedVariable;

    [Header("Wheels")]
    public WheelCollider frontLeftCollider, frontRightCollider, rearLeftCollider, rearRightCollider;
    public GameObject frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    private Rigidbody rb;
    private CarDriftController driftController;
    private float currentSpeedKMH;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        driftController = GetComponent<CarDriftController>();
        
        // Custom center of mass helps with arcade physics
        rb.centerOfMass = new Vector3(0, -0.5f, 0); 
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

        // Simple deceleration if no throttle is applied
        if (Mathf.Abs(inputHandler.Throttle) < 0.05f && Mathf.Abs(currentSpeedKMH) > 1f)
        {
            ApplyBrakes(config.brakeForce / 2f); // Decelerate gently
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
        // Add extra gravity for a heavy arcade feel (Physics.gravity is already negative)
        rb.AddForce(Physics.gravity * (config.customGravityMultiplier - 1f) * rb.mass, ForceMode.Force);

        // Anti-ice mechanics: we kill the lateral velocity when not drifting
        bool isDrifting = driftController != null && driftController.IsDrifting;
        
        // Dynamic grip: if player is steering hard, reduce lateral grip to allow weight transfer
        float steeringInput = Mathf.Abs(inputHandler.Steering);
        float currentGrip = isDrifting ? 0 : config.lateralGripForce * (1f - (steeringInput * 0.7f));

        if (currentGrip > 0 && Mathf.Abs(currentSpeedKMH) > 5f)
        {
            Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            Vector3 right = transform.right;
            float driftSpeed = Vector3.Dot(flatVelocity, right);
            
            // Arcade grip counter-force
            rb.AddForce(-right * driftSpeed * currentGrip * rb.mass, ForceMode.Force);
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
