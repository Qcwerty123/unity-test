using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private PlatformSwitch platformSwitch;
    [SerializeField] private VentDoor finalDoor;
    [SerializeField] private GameObject completionMessage;

    private bool completed;

    private void OnTriggerStay(Collider other)
    {
        if (completed || !platformSwitch.IsDeployed || !finalDoor.IsOpen)
            return;

        if (!other.TryGetComponent(out CharacterController character) ||
            !character.isGrounded ||
            !other.TryGetComponent(out PlayerMovement movement) ||
            !movement.isActiveAndEnabled)
            return;

        Vector3 fromExit = character.bounds.center - transform.position;
        if (Vector3.Dot(fromExit, transform.forward) < 0f)
            return;

        completed = true;
        movement.enabled = false;

        if (other.TryGetComponent(out PlayerInteraction interaction))
            interaction.enabled = false;

        movement.GetComponentInChildren<Animator>().SetFloat("Speed", 0f);
        completionMessage.SetActive(true);
    }
}
