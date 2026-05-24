using UnityEngine;

public class CarEffectsAudio : MonoBehaviour
{
    [Header("Dependencies")]
    private CarDriftController driftController;
    private CarInputHandler inputHandler;
    private Rigidbody refRb;

    [Header("Particle Systems")]
    public ParticleSystem RLWParticleSystem;
    public ParticleSystem RRWParticleSystem;
    public TrailRenderer RLWTireSkid;
    public TrailRenderer RRWTireSkid;
    public ParticleSystem nitroParticleSystem;

    [Header("Audio")]
    public AudioSource carEngineSound;
    public AudioSource tireScreechSound;
    public AudioSource nitroBoostSound;

    private float initialEnginePitch;

    void Start()
    {
        driftController = GetComponent<CarDriftController>();
        inputHandler = GetComponent<CarInputHandler>();
        refRb = GetComponent<Rigidbody>();

        if (carEngineSound != null)
            initialEnginePitch = carEngineSound.pitch;
    }

    void Update()
    {
        HandleAudio();
        HandleEffects();
    }

    private void HandleAudio()
    {
        if (carEngineSound != null && refRb != null)
        {
            carEngineSound.pitch = initialEnginePitch + (Mathf.Abs(refRb.linearVelocity.magnitude) / 25f);
        }

        if (inputHandler != null)
        {
            if (inputHandler.IsBoosting && nitroBoostSound != null && !nitroBoostSound.isPlaying)
            {
                nitroBoostSound.Play();
            }
            else if (!inputHandler.IsBoosting && nitroBoostSound != null && nitroBoostSound.isPlaying)
            {
                nitroBoostSound.Stop();
            }
        }

        bool shouldScreech = (driftController != null && driftController.IsDrifting) || 
                             (inputHandler != null && inputHandler.IsHandbrakePressed && refRb.linearVelocity.magnitude > 5f);
        
        if (tireScreechSound != null)
        {
            if (shouldScreech && !tireScreechSound.isPlaying) tireScreechSound.Play();
            else if (!shouldScreech && tireScreechSound.isPlaying) tireScreechSound.Stop();
        }
    }

    private void HandleEffects()
    {
        bool isDrifting = driftController != null && driftController.IsDrifting;
        bool isTractionLocked = inputHandler != null && inputHandler.IsHandbrakePressed;
        float speed = refRb != null ? refRb.linearVelocity.magnitude : 0f;

        if (RLWParticleSystem != null && RRWParticleSystem != null)
        {
            if (isDrifting && !RLWParticleSystem.isPlaying)
            {
                RLWParticleSystem.Play();
                RRWParticleSystem.Play();
            }
            else if (!isDrifting && RLWParticleSystem.isPlaying)
            {
                RLWParticleSystem.Stop();
                RRWParticleSystem.Stop();
            }
        }

        if (RLWTireSkid != null && RRWTireSkid != null)
        {
            bool shouldSkid = (isTractionLocked || isDrifting) && speed > 5f;
            RLWTireSkid.emitting = shouldSkid;
            RRWTireSkid.emitting = shouldSkid;
        }

        if (nitroParticleSystem != null && inputHandler != null)
        {
            if (inputHandler.IsBoosting && !nitroParticleSystem.isPlaying) nitroParticleSystem.Play();
            else if (!inputHandler.IsBoosting && nitroParticleSystem.isPlaying) nitroParticleSystem.Stop();
        }
    }
}
