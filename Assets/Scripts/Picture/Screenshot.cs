using UnityEngine;
using UnityEngine.InputSystem;

public class Screenshot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference m_screenShotAction;

    private void OnEnable()
    {
        m_screenShotAction.action.performed += OnScreenshot;
    }
    
    private void OnDisable()
    {
        m_screenShotAction.action.performed -= OnScreenshot;
    }

    private void OnScreenshot(InputAction.CallbackContext context)
    {
        print(context.phase);

        if (context.performed)
        {
            print("Attack performed");
        }
        else if (context.started)
        {
            print("Attack started");
        }
        else if (context.canceled)
        {
            print("Attack canceled");
        }
    }
}
