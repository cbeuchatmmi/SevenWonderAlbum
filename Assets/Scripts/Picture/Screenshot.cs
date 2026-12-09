using UnityEngine;
using UnityEngine.InputSystem;

public class Screenshot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference m_screenShotAction;

    private void OnEnable()
    {
        m_screenShotAction.action.performed += OnScreenshot;
        m_screenShotAction.action.started += OnScreenshot;
        m_screenShotAction.action.canceled += OnScreenshot;
    }
    
    private void OnDisable()
    {
        m_screenShotAction.action.started -= OnScreenshot;
        m_screenShotAction.action.performed -= OnScreenshot;
        m_screenShotAction.action.canceled -= OnScreenshot;
    }

    private void OnScreenshot(InputAction.CallbackContext context)
    {
        if (context.performed && GameManager.Instance.gameState == GameState.PICTURE)
        {
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/Screenshots/screenshot" + System.DateTime.Now.ToString("MM-dd-yy (HH-mm-ss)") + ".png");
            print("Screenshot saved in = " + Application.dataPath + "/Screenshots/screenshot" + System.DateTime.Now.ToString("MM-dd-yy (HH-mm-ss)") + ".png");
            PlaceInterestManager.Instance.GetPlaceInterest();
        }
    }
}
