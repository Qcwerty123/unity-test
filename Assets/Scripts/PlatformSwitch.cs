using System;
using System.Collections;
using UnityEngine;

public sealed class PlatformSwitch : Interactable
{
    [SerializeField] private MeshCollider[] platforms = Array.Empty<MeshCollider>();
    [SerializeField] private GameObject readyMarker;
    [SerializeField] private AudioSource deploymentSound;
    [SerializeField, Min(0.1f)] private float retractDistance = 1.85f;
    [SerializeField, Min(0.05f)] private float deployDuration = 0.6f;

    private Vector3[] deployedPositions;
    private Vector3[] retractedPositions;
    private bool activated;

    public bool IsDeployed { get; private set; }

    protected override bool IsAvailable => !activated;

    private void Awake()
    {
        if (platforms.Length == 0 || Array.Exists(platforms, platform => platform == null))
        {
            Debug.LogError("Assign the room's platform colliders to PlatformSwitch.", this);
            enabled = false;
            return;
        }

        deployedPositions = new Vector3[platforms.Length];
        retractedPositions = new Vector3[platforms.Length];

        for (int i = 0; i < platforms.Length; i++)
        {
            Transform step = platforms[i].transform;
            deployedPositions[i] = step.localPosition;
            retractedPositions[i] = step.localPosition
                + step.parent.InverseTransformVector(Vector3.back * retractDistance);

            platforms[i].enabled = false;
            step.localPosition = retractedPositions[i];
        }
    }

    public override bool TryInteract()
    {
        if (!isActiveAndEnabled || !IsAvailable)
            return false;

        activated = true;
        if (readyMarker != null)
            readyMarker.SetActive(false);
        if (deploymentSound != null)
            deploymentSound.Play();

        StartCoroutine(Deploy());
        return true;
    }

    private IEnumerator Deploy()
    {
        for (float elapsed = 0f; elapsed < deployDuration; elapsed += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / deployDuration);
            for (int i = 0; i < platforms.Length; i++)
            {
                platforms[i].transform.localPosition =
                    Vector3.Lerp(retractedPositions[i], deployedPositions[i], progress);
            }

            yield return null;
        }

        for (int i = 0; i < platforms.Length; i++)
        {
            platforms[i].transform.localPosition = deployedPositions[i];
            platforms[i].enabled = true;
        }

        IsDeployed = true;
    }
}
