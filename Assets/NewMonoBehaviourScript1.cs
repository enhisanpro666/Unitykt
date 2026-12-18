using UnityEngine;

public class MonsterAnimation : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("Hit");
        }
    }

    public void Message()
    {
        Debug.Log("Анимация выполнена");
    }
}
