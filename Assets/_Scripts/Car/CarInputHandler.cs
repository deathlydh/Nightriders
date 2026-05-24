using UnityEngine;
using YG;


public class CarInputHandler : MonoBehaviour
{
    [Header("Touch Controls (Optional)")]
    public bool useTouchControls = false;
    public PrometeoTouchInput throttlePTI;
    public PrometeoTouchInput reversePTI;
    public PrometeoTouchInput turnRightPTI;
    public PrometeoTouchInput turnLeftPTI;
    public PrometeoTouchInput handbrakePTI;

    public float Throttle { get; private set; }
    public float Steering { get; private set; }
    public bool IsHandbrakePressed { get; private set; }
    public bool IsBoosting { get; private set; }

    void Start()
    {
        // Auto-detect mobile platform using Yandex Games SDK
        if (YG2.envir.isMobile)
        {
            useTouchControls = true;
            Debug.Log("CarInputHandler: Mobile detected. Enabling touch controls.");
            
            // Attempt to auto-find buttons if not assigned in inspector
            if (!TouchInputsValid())
            {
                TryFindTouchButtons();
            }
        }
    }

    private void TryFindTouchButtons()
    {
        // Search for buttons by specific names in the scene if they are not manually assigned
        PrometeoTouchInput[] allTouchInputs = FindObjectsByType<PrometeoTouchInput>(FindObjectsSortMode.None);
        foreach (var input in allTouchInputs)
        {
            string name = input.gameObject.name.ToLower();
            if (name.Contains("gas") || name.Contains("throttle")) throttlePTI = input;
            else if (name.Contains("reverse") || name.Contains("brake")) reversePTI = input;
            else if (name.Contains("left")) turnLeftPTI = input;
            else if (name.Contains("right")) turnRightPTI = input;
            else if (name.Contains("handbrake")) handbrakePTI = input;
        }
    }

    void Update()
    {
        if (useTouchControls && TouchInputsValid())
        {
            HandleTouchInput();
        }
        else
        {
            HandleKeyboardInput();
        }
    }


    private bool TouchInputsValid()
    {
        return throttlePTI != null && reversePTI != null && turnRightPTI != null && turnLeftPTI != null && handbrakePTI != null;
    }

    private void HandleKeyboardInput()
    {
        float targetThrottle = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) targetThrottle = 1f;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) targetThrottle = -1f;

        float targetSteering = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) targetSteering = 1f;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) targetSteering = -1f;

        Throttle = Mathf.MoveTowards(Throttle, targetThrottle, Time.deltaTime * 5f);
        Steering = Mathf.MoveTowards(Steering, targetSteering, Time.deltaTime * 5f);

        IsHandbrakePressed = Input.GetKey(KeyCode.Space);
        IsBoosting = Input.GetKey(KeyCode.LeftShift);
    }

    private void HandleTouchInput()
    {
        float targetThrottle = 0f;
        if (throttlePTI.buttonPressed) targetThrottle = 1f;
        else if (reversePTI.buttonPressed) targetThrottle = -1f;

        float targetSteering = 0f;
        if (turnRightPTI.buttonPressed) targetSteering = 1f;
        else if (turnLeftPTI.buttonPressed) targetSteering = -1f;

        Throttle = Mathf.MoveTowards(Throttle, targetThrottle, Time.deltaTime * 5f);
        Steering = Mathf.MoveTowards(Steering, targetSteering, Time.deltaTime * 5f);
        
        IsHandbrakePressed = handbrakePTI.buttonPressed;
        IsBoosting = false; // Add touch button later if needed
    }
}
