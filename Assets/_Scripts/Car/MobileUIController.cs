using UnityEngine;
using YG;

public class MobileUIController : MonoBehaviour
{
    [Tooltip("Target Canvas or Panel that contains mobile buttons")]
    public GameObject mobilePanel;

    void Awake()
    {
        if (mobilePanel == null) mobilePanel = gameObject;
    }

    void Start()
    {
        // Check platform on start
        UpdateUIVisibility();
    }

    private void UpdateUIVisibility()
    {
        bool isMobile = YG2.envir.isMobile;
        
        // Hide on PC, show on Mobile
        if (mobilePanel != null)
        {
            mobilePanel.SetActive(isMobile);
            Debug.Log($"MobileUIController: Platform is {(isMobile ? "Mobile" : "PC")}. UI visibility set to {isMobile}.");
        }
    }
}
