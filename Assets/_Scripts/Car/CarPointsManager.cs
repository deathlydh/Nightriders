using UnityEngine;
using YG; 
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class CarPointsManager : MonoBehaviour
{
    private CarConfigSO config;
    private CarDriftController driftController;
    private CameraController1 cameraController;
    
    void Start()
    {
        driftController = GetComponent<CarDriftController>();
        cameraController = FindFirstObjectByType<CameraController1>();
        var engine = GetComponent<CarEngine>();
        if (engine != null) config = engine.config;

        if (driftController == null) Debug.LogError("CarPointsManager: CarDriftController not found on " + name);
        if (config == null) Debug.LogError("CarPointsManager: Config not found via CarEngine on " + name);
    }

    
    [Header("Shared Variables (Scriptable Objects)")]
    public FloatVariable driftPointsVariable;
    public FloatVariable savedPointsVariable;
    public FloatVariable crashPointsVariable;
    public FloatVariable comboMultiplierVariable;

    private float currentDriftSessionPoints;
    private float currentMultiplier = 1f;
    private float timeSinceLastAction;
    private float saveDelay = 3.0f;


    void Update()
    {
        HandleDriftPoints();
    }

    private void HandleDriftPoints()
    {
        if (driftController != null && driftController.IsDrifting && Time.timeScale > 0)
        {
            // Increase multiplier while drifting
            currentMultiplier = Mathf.Min(config.comboMultiplierMax, currentMultiplier + config.comboGrowthRate * Time.deltaTime);
            UpdateComboUI();

            currentDriftSessionPoints += (config.pointsPerSecondDrifting * currentMultiplier) * Time.deltaTime;
            int displayPoints = Mathf.RoundToInt(currentDriftSessionPoints);
            
            if (driftPointsVariable != null) 
                driftPointsVariable.SetValue(displayPoints);
            
            timeSinceLastAction = 0f;
        }
        else if (currentDriftSessionPoints > 0)
        {
            timeSinceLastAction += Time.deltaTime;
            
            // Multiplier decay after some silence
            if (timeSinceLastAction >= config.comboExpirationTime)
            {
                currentMultiplier = 1f;
                UpdateComboUI();
            }

            if (timeSinceLastAction >= saveDelay)
            {
                SaveDriftPoints();
            }
        }
    }

    private void UpdateComboUI()
    {
        if (comboMultiplierVariable != null)
            comboMultiplierVariable.SetValue(currentMultiplier);
    }


    private void SaveDriftPoints()
    {
        int pointsToAdd = Mathf.RoundToInt(currentDriftSessionPoints);
        if (pointsToAdd <= 0) return;

        if (savedPointsVariable != null)
        {
            savedPointsVariable.ApplyChange(pointsToAdd);
        }

        // Award money using RedefinePlayerPrefs
        int currentTotal = PlayerPrefs.GetInt("SavedPoints", 0);
        PlayerPrefs.SetInt("SavedPoints", currentTotal + pointsToAdd);
        YG2.SaveProgress();
        
        currentDriftSessionPoints = 0f;
        driftPointsVariable.SetValue(0);
        timeSinceLastAction = 0f;
    }


    public void AddCrashPoints(float amount)
    {
        if (cameraController != null) cameraController.TriggerShake(0.5f);
        
        if (crashPointsVariable != null) 
        {
            float currentCrash = crashPointsVariable.Value;
            crashPointsVariable.SetValue(currentCrash + amount);
        }
        
        if (savedPointsVariable != null)
        {
            savedPointsVariable.ApplyChange(Mathf.RoundToInt(amount));
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (cameraController != null) cameraController.TriggerShake(0.8f);
            
            currentDriftSessionPoints = 0f;
            currentMultiplier = 1f;
            UpdateComboUI();
            
            driftPointsVariable.SetValue(0);
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Crash"))
        {
            AddCrashPoints(config.pointsOnCrash);
        }
    }
}
