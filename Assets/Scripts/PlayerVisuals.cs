using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;

    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int fallingStateHash = Animator.StringToHash("Falling");
    private readonly int deadStateHash = Animator.StringToHash("Death");


    private void OnEnable()
    {
        playerController.OnStateChanged += UpdateAnimatorState;
    }
    void Update()
    {
        

        switch (playerController.GetFacingDirection())
        {
            case PlayerController.FacingDirection.left:
                bodyRenderer.flipX = true;
                break;
            case PlayerController.FacingDirection.right:
                bodyRenderer.flipX = false;
                break;
        }
    }

    private void UpdateAnimatorState()
    {
        switch (playerController.CurrentState)
        {
            case CharacterState.idle:
                animator.Play(idleStateHash);
                break;
            case CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case CharacterState.falling:
                animator.Play(fallingStateHash);
                break;
            case CharacterState.dead:
                animator.Play(deadStateHash);
                break;
        }
    }

    private void Ondisable()
    {
        playerController.OnStateChanged -= UpdateAnimatorState;
    }
}
