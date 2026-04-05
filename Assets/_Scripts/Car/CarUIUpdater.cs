using UnityEngine;
using UnityEngine.UI;

public class CarUIUpdater : MonoBehaviour
{
    [Header("UI Elements")]
    public Text carSpeedText;
    public Text driftPointsText;
    public Text savedPointsText;
    public Text crashPointsText;

    [Header("Shared Variables")]
    public FloatVariable carSpeedVariable;
    public FloatVariable driftPointsVariable;
    public FloatVariable savedPointsVariable;
    public FloatVariable crashPointsVariable;
    
    [Header("Refresh Rate")]
    public bool usePolling = true; // Fallback for easier setup
    
    void Update()
    {
        if (usePolling) UpdateAll();
    }

    void OnEnable()
    {
        if (carSpeedVariable != null) carSpeedVariable.OnValueChanged += UpdateSpeedUI;
        if (driftPointsVariable != null) driftPointsVariable.OnValueChanged += UpdateDriftUI;
        if (savedPointsVariable != null) savedPointsVariable.OnValueChanged += UpdateSavedUI;
        if (crashPointsVariable != null) crashPointsVariable.OnValueChanged += UpdateCrashUI;

        // Initial update
        UpdateAll();
    }

    void OnDisable()
    {
        if (carSpeedVariable != null) carSpeedVariable.OnValueChanged -= UpdateSpeedUI;
        if (driftPointsVariable != null) driftPointsVariable.OnValueChanged -= UpdateDriftUI;
        if (savedPointsVariable != null) savedPointsVariable.OnValueChanged -= UpdateSavedUI;
        if (crashPointsVariable != null) crashPointsVariable.OnValueChanged -= UpdateCrashUI;
    }

    public void UpdateAll()
    {
        if (carSpeedVariable != null) UpdateSpeedUI(carSpeedVariable.Value);
        if (driftPointsVariable != null) UpdateDriftUI(driftPointsVariable.Value);
        if (savedPointsVariable != null) UpdateSavedUI(savedPointsVariable.Value);
        if (crashPointsVariable != null) UpdateCrashUI(crashPointsVariable.Value);
    }

    private void UpdateSpeedUI(float value)
    {
        if (carSpeedText != null) carSpeedText.text = Mathf.RoundToInt(value).ToString();
    }

    private void UpdateDriftUI(float value)
    {
        if (driftPointsText != null) driftPointsText.text = Mathf.RoundToInt(value).ToString();
    }

    private void UpdateSavedUI(float value)
    {
        if (savedPointsText != null) savedPointsText.text = Mathf.RoundToInt(value).ToString();
    }

    private void UpdateCrashUI(float value)
    {
        if (crashPointsText != null) crashPointsText.text = Mathf.RoundToInt(value).ToString();
    }
}
