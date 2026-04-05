using UnityEngine;
using YG; 
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class CarPointsManager : MonoBehaviour
{
    [Header("Dependencies")]
    public CarConfigSO config;
    private CarDriftController driftController;
    
    void Start()
    {
        driftController = GetComponent<CarDriftController>();
        if (driftController == null) Debug.LogError("CarPointsManager: CarDriftController not found on " + name);
    }
    
    [Header("Shared Variables (Scriptable Objects)")]
    public FloatVariable driftPointsVariable;
    public FloatVariable savedPointsVariable;
    public FloatVariable crashPointsVariable;

    private float currentDriftSessionPoints;
    private float timeSinceLastDrift;
    private float saveDelay = 3.0f;

    void Update()
    {
        HandleDriftPoints();
    }

    private void HandleDriftPoints()
    {
        if (driftController != null && driftController.IsDrifting && Time.timeScale > 0)
        {
            currentDriftSessionPoints += config.pointsPerSecondDrifting * Time.deltaTime;
            int displayPoints = Mathf.RoundToInt(currentDriftSessionPoints);
            
            if (driftPointsVariable != null) 
                driftPointsVariable.SetValue(displayPoints);
            
            timeSinceLastDrift = 0f;
        }
        else if (currentDriftSessionPoints > 0)
        {
            timeSinceLastDrift += Time.deltaTime;
            if (timeSinceLastDrift >= saveDelay)
            {
                SaveDriftPoints();
            }
        }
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
        timeSinceLastDrift = 0f;
    }

    public void AddCrashPoints(float amount)
    {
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
            currentDriftSessionPoints = 0f;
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
