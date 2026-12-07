using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(PlayerInteraction))]
public sealed class PlayerLife : MonoBehaviour
{
    private enum State
    {
        Playing,
        Dying,
        Dead,
        Completed
    }

    private static readonly int DeadId = Animator.StringToHash("Dead");
    private static readonly int DeathStateId = Animator.StringToHash("Death");
    private static readonly int SpeedId = Animator.StringToHash("Speed");

    // Match Char9's visible pose to the landing surface as Death01 plays.
    private static readonly AnimationCurve DeathModelDrop = new AnimationCurve(
        new Keyframe(0.35f, 0f),
        new Keyframe(0.38f, 0.24f, 7f, 7f),
        new Keyframe(0.43f, 0.47f, 0.6f, 0.6f),
        new Keyframe(0.51f, 0.48f),
        new Keyframe(0.63f, 0.56f));

    [SerializeField] private GameplayHud hud;

    private State state = State.Playing;
    private PlayerMovement movement;
    private PlayerInteraction interaction;
    private Animator animator;
    private Vector3 modelRestPosition;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        interaction = GetComponent<PlayerInteraction>();
        animator = GetComponentInChildren<Animator>();
        modelRestPosition = animator.transform.localPosition;
    }

    public void Die()
    {
        if (state != State.Playing)
            return;

        state = State.Dying;
        StopControls();
        if (hud != null)
            hud.ShowDeath();
    }

    private void LateUpdate()
    {
        if (state == State.Dying && movement.IsGrounded)
        {
            state = State.Dead;
            movement.enabled = false;
            animator.SetBool(DeadId, true);
        }

        if (state != State.Dead)
            return;

        AnimatorStateInfo animation = animator.GetCurrentAnimatorStateInfo(0);
        if (animation.shortNameHash == DeathStateId)
        {
            float drop = DeathModelDrop.Evaluate(Mathf.Clamp01(animation.normalizedTime));
            animator.transform.localPosition = modelRestPosition - Vector3.up * drop;
        }
    }

    public bool TryComplete()
    {
        if (state != State.Playing)
            return false;

        state = State.Completed;
        StopControls();
        movement.enabled = false;
        if (hud != null)
            hud.ShowCompletion();

        return true;
    }

    private void StopControls()
    {
        movement.LockInput();
        interaction.enabled = false;
        animator.SetFloat(SpeedId, 0f);
    }
}
