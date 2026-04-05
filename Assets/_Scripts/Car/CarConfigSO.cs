using UnityEngine;

[CreateAssetMenu(menuName = "Nightriders/Car Config")]
public class CarConfigSO : ScriptableObject
{
    [Header("Speed & Acceleration")]
    public float maxSpeed = 90f;
    public float maxReverseSpeed = 45f;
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
    // Here we define parameters to make the car feel snappy, not like on ice
    [Tooltip("How strongly the car snaps back into alignment when drifting finishes")]
    public float driftSnapForce = 15f; 
    [Tooltip("Lateral counter-force to prevent ice sliding during normal drive")]
    public float lateralGripForce = 20f; 
    [Tooltip("Arcade 'heavy' gravity so the car doesn't bounce off easily")]
    public float customGravityMultiplier = 4f;

    [Header("Points System")]
    public float pointsPerSecondDrifting = 5f;
    public int pointsOnCrash = 100;
}
