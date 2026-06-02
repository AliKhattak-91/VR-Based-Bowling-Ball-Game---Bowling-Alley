using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TeleportationActivator : MonoBehaviour
{
    public XRRayInteractor teleportInteractor;
    public InputActionProperty teleportActivateAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        teleportInteractor.gameObject.SetActive(false);

        teleportActivateAction.action.performed += OnTeleportActivate;
    }

    // Update is called once per frame
    void Update()
    {
        if (teleportActivateAction.action.WasReleasedThisFrame())
        {
            teleportInteractor.gameObject.SetActive(false);
        }
    }

    private void OnTeleportActivate(InputAction.CallbackContext context)
    {
        teleportInteractor.gameObject.SetActive(true);
    }
}
