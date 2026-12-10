using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] Transform cameraPivot;
    [SerializeField] float distance = 3f;
    [SerializeField] LayerMask raycastMask;
    bool isHomelander = false;

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            isHomelander = true;
        }else
        {
            isHomelander = false;
        }
    }


    void TryInteract()
    {
        Debug.DrawRay(cameraPivot.position, cameraPivot.forward * distance, Color.red, 2f);

        if (Physics.Raycast(cameraPivot.position, cameraPivot.forward, out RaycastHit hit, distance, raycastMask, QueryTriggerInteraction.Ignore))
        {
            Interactable target = hit.collider.GetComponentInParent<Interactable>();
            if (target != null)
            {
                target.Interact();
            }
        }
    }

    void Update()
    {
        if (isHomelander)
        {
            TryInteract();
        }
    }
}
