using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(Animator))]
public class AnimatorController : MonoBehaviour
{
    public string speedParam = "Speed";
    public string jumpParam = "isJumping";

    private PlayerController playerController;
    private Animator animator;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float speedValue = playerController.GetCurrentMoveSpeed();
        animator.SetFloat(speedParam, speedValue);
        animator.SetBool(jumpParam, playerController.IsJumping);
    }
}