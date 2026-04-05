using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarDriftController : MonoBehaviour
{
    [Header("Dependencies")]
    public CarConfigSO config;
    public CarInputHandler inputHandler;
    private CarEngine carEngine;

    public bool IsDrifting { get; private set; }
    
    private Rigidbody rb;
    private float driftingAxis;
    private bool wasDrifting;

    private WheelFrictionCurve FLwheelFriction, FRwheelFriction, RLwheelFriction, RRwheelFriction;
    private float FLWextremumSlip, FRWextremumSlip, RLWextremumSlip, RRWextremumSlip;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        carEngine = GetComponent<CarEngine>();
        
        if (carEngine != null)
            SaveDefaultFriction();
    }

    private void SaveDefaultFriction()
    {
        FLwheelFriction = carEngine.frontLeftCollider.sidewaysFriction;
        FLWextremumSlip = FLwheelFriction.extremumSlip;

        FRwheelFriction = carEngine.frontRightCollider.sidewaysFriction;
        FRWextremumSlip = FRwheelFriction.extremumSlip;

        RLwheelFriction = carEngine.rearLeftCollider.sidewaysFriction;
        RLWextremumSlip = RLwheelFriction.extremumSlip;

        RRwheelFriction = carEngine.rearRightCollider.sidewaysFriction;
        RRWextremumSlip = RRwheelFriction.extremumSlip;
    }

    void FixedUpdate()
    {
        float sideSlip = GetSideSlipAngle();
        bool isHandbrake = inputHandler.IsHandbrakePressed;
        
        // Threshold for dynamic drift (weight transfer) - around 15-20 degrees
        bool isSlipping = Mathf.Abs(sideSlip) > 15f && rb.linearVelocity.magnitude > 5f;

        if (isHandbrake || isSlipping)
        {
            ApplyDriftFriction(isHandbrake ? config.handbrakeDriftMultiplier : config.handbrakeDriftMultiplier * 0.6f);
            IsDrifting = Mathf.Abs(sideSlip) > 10f; // Confirm drifting state
        }
        else
        {
            RecoverTraction();
            IsDrifting = false;
        }
    }

    private float GetSideSlipAngle()
    {
        // Angle between forward direction and velocity direction
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        if (localVelocity.magnitude < 0.1f) return 0f;
        
        return Mathf.Atan2(localVelocity.x, localVelocity.z) * Mathf.Rad2Deg;
    }

    private void ApplyDriftFriction(float targetMultiplier)
    {
        wasDrifting = true;
        driftingAxis = Mathf.MoveTowards(driftingAxis, 1f, Time.deltaTime * 2f);

        SetFrictionMultiplier(targetMultiplier * driftingAxis);
    }

    private void RecoverTraction()
    {
        wasDrifting = false;
        driftingAxis -= Time.deltaTime / 1.5f;
        if (driftingAxis < 0f) driftingAxis = 0f;

        IsDrifting = false;

        if (driftingAxis > 0f)
        {
            SetFrictionMultiplier(Mathf.Lerp(1f, config.handbrakeDriftMultiplier, driftingAxis));
        }
        else
        {
            SetFrictionMultiplier(1f);
        }
    }

    private void SetFrictionMultiplier(float multiplier)
    {
        // For WheelColliders, reducing 'extremumSlip' or 'stiffness' is key
        // We use multiplier to scale the stiffness to allow the car to slide sideways
        float stiffness = Mathf.Lerp(1.0f, 0.35f, driftingAxis * multiplier / config.handbrakeDriftMultiplier);
        
        FLwheelFriction.stiffness = stiffness;
        carEngine.frontLeftCollider.sidewaysFriction = FLwheelFriction;

        FRwheelFriction.stiffness = stiffness;
        carEngine.frontRightCollider.sidewaysFriction = FRwheelFriction;

        RLwheelFriction.stiffness = stiffness;
        carEngine.rearLeftCollider.sidewaysFriction = RLwheelFriction;

        RRwheelFriction.stiffness = stiffness;
        carEngine.rearRightCollider.sidewaysFriction = RRwheelFriction;
    }
}
