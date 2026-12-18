using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            animator.SetTrigger("Jump");

        if (Input.GetKeyDown(KeyCode.E))
            animator.SetTrigger("Boom");

        if (Input.GetKeyDown(KeyCode.R))
            animator.SetTrigger("Run");
    }
}
