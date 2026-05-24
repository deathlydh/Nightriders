using UnityEngine;

[CreateAssetMenu(menuName = "Nightriders/Car Config")]
public class CarConfigSO : ScriptableObject
{
    [Header("Speed & Acceleration")]
    public float maxSpeed = 65f;
    public float maxReverseSpeed = 30f;
    public float accelerationMultiplier = 2f;
    public float boostMultiplier = 2f; // For drift boost / nitro
    public float decelerationMultiplier = 2f;

    [Header("Steering & Handling")]
    public float maxSteeringAngle = 27f;
    [Tooltip("How fast the wheels reach target angle")]
    public float steeringSpeed = 0.2f;
    [Tooltip("Counter-steering assistance (0 = none, 1 = full) for easier drifting")]
    [Range(0, 1)] public float steeringAssistance = 0.5f;
    public float brakeForce = 350f;
    public float handbrakeDriftMultiplier = 5f;

    [Header("Arcade Physics (Game Designer Tweaks)")]
    [Tooltip("Direct torque for snappy rotation (replaces wheel friction dependence)")]
    public float steeringTorque = 5f;
    [Tooltip("Rotation limit to prevent uncontrollable spinning")]
    public float maxAngularVelocity = 3f;
    [Tooltip("ESP: Counter-force to stop over-rotation automatically")]
    public float stabilityAssist = 1.5f;

    [Tooltip("How strongly the car snaps back into alignment when drifting finishes")]
    public float driftSnapForce = 15f; 
    [Tooltip("Lateral counter-force to prevent ice sliding during normal drive")]
    public float lateralGripForce = 20f; 
    [Tooltip("Arcade 'heavy' gravity so the car doesn't bounce off easily")]
    public float customGravityMultiplier = 4f;

    [Header("Points System")]
    public float pointsPerSecondDrifting = 5f;
    public int pointsOnCrash = 100;

    [Header("Combo System")]
    public float comboMultiplierMax = 5f;
    public float comboExpirationTime = 2.0f;
    public float comboGrowthRate = 0.1f; // Per second drifting

}
