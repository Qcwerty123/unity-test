using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class VentDoor : Interactable
{
    [SerializeField] private Transform panel;
    [SerializeField] private AudioSource openingSound;
    [SerializeField, Min(0.1f)] private float liftDistance = 3f;
    [SerializeField, Min(0.05f)] private float openDuration = 0.45f;

    private BoxCollider blocker;
    private bool openingOrOpen;

    public bool IsOpen { get; private set; }

    protected override bool IsAvailable => panel != null && !openingOrOpen;

    private void Awake()
    {
        blocker = GetComponent<BoxCollider>();
    }

    public override bool TryInteract()
    {
        if (!IsAvailable)
            return false;

        openingOrOpen = true;
        if (openingSound != null)
            openingSound.Play();

        StartCoroutine(Open());
        return true;
    }

    private IEnumerator Open()
    {
        Vector3 start = panel.localPosition;
        Vector3 end = start + panel.parent.InverseTransformVector(Vector3.up * liftDistance);

        for (float elapsed = 0f; elapsed < openDuration; elapsed += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / openDuration);
            panel.localPosition = Vector3.Lerp(start, end, progress);
            yield return null;
        }

        panel.localPosition = end;
        blocker.enabled = false;
        IsOpen = true;
    }
}
