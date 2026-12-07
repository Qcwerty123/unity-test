using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private PlatformSwitch platformSwitch;
    [SerializeField] private VentDoor finalDoor;

    private bool completed;

    private void OnTriggerStay(Collider other)
    {
        if (completed || !platformSwitch.IsDeployed || !finalDoor.IsOpen)
            return;

        if (!other.TryGetComponent(out CharacterController character) ||
            !character.isGrounded ||
            !other.TryGetComponent(out PlayerLife life))
            return;

        Vector3 fromExit = character.bounds.center - transform.position;
        if (Vector3.Dot(fromExit, transform.forward) >= 0f)
            completed = life.TryComplete();
    }
}
