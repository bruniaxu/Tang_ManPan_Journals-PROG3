using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer bodyRenderer;
    public PlayerController playerController;

    //animation names from the week 13 controller
    private readonly int idleStateHash = Animator.StringToHash("Idle");
    private readonly int walkingStateHash = Animator.StringToHash("Walking");
    private readonly int jumpingStateHash = Animator.StringToHash("Jumping");
    private readonly int fallingStateHash = Animator.StringToHash("Falling");
    private readonly int deathStateHash = Animator.StringToHash("Death");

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

    private void OnEnable()
    {
        //listen for state changes
        playerController.OnStateChanged += UpdateAnimatorState; 
    }

    void Start()
    {
        //set the starting animation
        UpdateAnimatorState(); 
    }

    //play the animation for the current state
    private void UpdateAnimatorState()
    {
        switch (playerController.CurrentState)
        {
            case PlayerController.CharacterState.idle:
                animator.Play(idleStateHash);
                break;
            case PlayerController.CharacterState.walking:
                animator.Play(walkingStateHash);
                break;
            case PlayerController.CharacterState.jumping:
                animator.Play(jumpingStateHash);
                break;
            case PlayerController.CharacterState.falling:
                animator.Play(fallingStateHash);
                break;
            case PlayerController.CharacterState.dead:
                animator.Play(deathStateHash);
                break;
        }
    }

    private void OnDisable()
    {
        //stop listening when disabled
        playerController.OnStateChanged -= UpdateAnimatorState; 
    }

}
