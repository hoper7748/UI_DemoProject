using UnityEngine.UI;
using UnityEngine;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void Start()
    {
        animator= GetComponent<Animator>();
    }


    public void OnHoldEvent()
    {
        animator.SetBool("Hold", true);
    }

    public void OffHoldEvent()
    {
        animator.SetBool("Hold", false);
    }

    public void OnPointerUpEvent()
    {
        animator.SetTrigger("Pop");
    }
}
