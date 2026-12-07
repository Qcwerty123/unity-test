using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public sealed class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private LayerMask collisionMask = 1;
    [SerializeField, Min(0.1f)] private float distance = 4f;
    [SerializeField, Min(0f)] private float sensitivity = 4f;
    [SerializeField, Min(0.01f)] private float collisionRadius = 0.2f;
    [SerializeField, Min(0f)] private float collisionPadding = 0.05f;
    [SerializeField, Min(0.1f)] private float extendSpeed = 6f;

    private float yaw;
    private float pitch = 20f;
    private float currentDistance;
    private bool canOrbit;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("Assign CameraTarget to ThirdPersonCamera.", this);
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;
        currentDistance = distance;
        PositionCamera(0f);
    }

    private void LateUpdate()
    {
        bool pressed = Input.GetMouseButtonDown(0);
        bool held = Input.GetMouseButton(0);
        bool pressedOverUi = pressed && EventSystem.current != null
            && EventSystem.current.IsPointerOverGameObject();
        Vector2 mouseDelta = held
            ? new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"))
            : Vector2.zero;

        ApplyOrbitInput(pressed, held, pressedOverUi, mouseDelta);
        PositionCamera(Time.deltaTime);
    }

    private void ApplyOrbitInput(bool pressed, bool held, bool pressedOverUi, Vector2 mouseDelta)
    {
        if (pressed)
            canOrbit = !pressedOverUi;

        if (!held)
            canOrbit = false;

        if (!canOrbit)
            return;

        yaw += mouseDelta.x * sensitivity;
        pitch = Mathf.Clamp(pitch - mouseDelta.y * sensitivity, -20f, 65f);
    }

    private void PositionCamera(float deltaTime)
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position;
        Vector3 backward = rotation * Vector3.back;
        float safeDistance = distance;

        if (Physics.SphereCast(pivot, collisionRadius, backward, out RaycastHit hit,
                distance, collisionMask, QueryTriggerInteraction.Ignore))
            safeDistance = Mathf.Max(0f, hit.distance - collisionPadding);

        currentDistance = safeDistance < currentDistance
            ? safeDistance
            : Mathf.MoveTowards(currentDistance, safeDistance, extendSpeed * deltaTime);

        transform.SetPositionAndRotation(pivot + backward * currentDistance, rotation);
    }
}
