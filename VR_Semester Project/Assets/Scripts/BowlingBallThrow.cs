using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BowlingBallThrow : MonoBehaviour
{
   Rigidbody rb;
   XRGrabInteractable xrGrab;
   public Transform mainCamera;
   public float throwForce = 0;
   public InputActionProperty triggerValue;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        xrGrab = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        bool isGrabbed = xrGrab.isSelected;
        float trigger = triggerValue.action.ReadValue<float>();
        if(trigger>0 && isGrabbed)
        {
            xrGrab.interactionManager.SelectExit(xrGrab.firstInteractorSelecting, xrGrab);
            rb.AddForce(mainCamera.forward * throwForce, ForceMode.Impulse);
        }
    }
}
