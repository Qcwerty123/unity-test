using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float range = 1.8f;

    protected abstract bool IsAvailable { get; }

    public bool IsInReach(Vector3 origin, LayerMask obstacleMask)
    {
        if (!isActiveAndEnabled || !IsAvailable || (transform.position - origin).sqrMagnitude > range * range)
            return false;

        if (!Physics.Linecast(origin, transform.position, out RaycastHit hit,
                obstacleMask, QueryTriggerInteraction.Ignore))
            return true;

        return hit.collider.GetComponentInParent<Interactable>() == this;
    }

    public abstract bool TryInteract();
}
