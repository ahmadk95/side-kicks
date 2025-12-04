using UnityEngine;

public class FoxyAnimator : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("[FoxyAnimator] No Animator found on this GameObject!");
        }
    }

    public void SetPlay(bool value)
    {
        animator?.SetBool("HappyStart", value);
    }

    public void SetFeed(bool value)
    {
        animator?.SetBool("EatStart", value);
    }

    public void SetClean(bool value)
    {
        animator?.SetBool("CleanStart", value);
    }

    public void SetSleep(bool value)
    {
        animator?.SetBool("SleepStart", value);
    }
}