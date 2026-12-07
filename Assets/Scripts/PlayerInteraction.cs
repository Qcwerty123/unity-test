using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Button interactButton;
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask obstacleMask = 1;
    [SerializeField] private Interactable[] targets = Array.Empty<Interactable>();

    private static readonly int InteractId = Animator.StringToHash("Interact");

    private CharacterController controller;
    private Interactable currentTarget;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnDisable()
    {
        currentTarget = null;

        if (interactButton != null)
            interactButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        currentTarget = controller.isGrounded ? FindNearest(controller.bounds.center) : null;
        bool showIcon = currentTarget != null;
        if (interactButton.gameObject.activeSelf != showIcon)
            interactButton.gameObject.SetActive(showIcon);
    }

    public void TryInteract()
    {
        if (!isActiveAndEnabled || !controller.isGrounded || currentTarget == null ||
            !currentTarget.IsInReach(controller.bounds.center, obstacleMask) || !currentTarget.TryInteract())
            return;

        animator.SetTrigger(InteractId);
        currentTarget = null;
        interactButton.gameObject.SetActive(false);
    }

    private Interactable FindNearest(Vector3 origin)
    {
        Interactable nearest = null;
        float nearestDistance = float.PositiveInfinity;

        foreach (Interactable target in targets)
        {
            if (target == null)
                continue;

            float distance = (target.transform.position - origin).sqrMagnitude;
            if (distance >= nearestDistance || !target.IsInReach(origin, obstacleMask))
                continue;

            nearest = target;
            nearestDistance = distance;
        }

        return nearest;
    }
}
