
using UnityEngine;
using System.Collections;

public class SlimeAnimationController : MonoBehaviour
{
    [Header("Animator")]
    public Animator slimeAnimator;

    [Header("Idle Settings")]
    public float idleInterval = 10f;

    private Coroutine idleCoroutine;

    private void Start()
    {
        if (slimeAnimator == null)
            slimeAnimator = GetComponent<Animator>();

        PlayIdle();
    }

    public void PlayIdle()
    {
        StopIdleTimer();

        slimeAnimator.ResetTrigger("Happy");
        slimeAnimator.ResetTrigger("Sad");
        slimeAnimator.ResetTrigger("Angry");
        slimeAnimator.ResetTrigger("Crying");
        slimeAnimator.ResetTrigger("Scared");
        slimeAnimator.ResetTrigger("Shocked");

        slimeAnimator.SetTrigger("Idle");

        idleCoroutine = StartCoroutine(IdleTimer());
    }

    private IEnumerator IdleTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(idleInterval);

            slimeAnimator.SetTrigger("Idle");
        }
    }

    public void PlayHappy()
    {
        PlayEmotion("Happy");
    }

    public void PlaySad()
    {
        PlayEmotion("Sad");
    }

    public void PlayAngry()
    {
        PlayEmotion("Angry");
    }

    public void PlayCrying()
    {
        PlayEmotion("Crying");
    }

    public void PlayScared()
    {
        PlayEmotion("Scared");
    }

    public void PlayShocked()
    {
        PlayEmotion("Shocked");
    }

    private void PlayEmotion(string emotion)
    {
        StopIdleTimer();

        slimeAnimator.ResetTrigger("Idle");
        slimeAnimator.ResetTrigger("Happy");
        slimeAnimator.ResetTrigger("Sad");
        slimeAnimator.ResetTrigger("Angry");
        slimeAnimator.ResetTrigger("Crying");
        slimeAnimator.ResetTrigger("Scared");
        slimeAnimator.ResetTrigger("Shocked");

        slimeAnimator.SetTrigger(emotion);

        // Timer Idle dimulai kembali setelah emosi dipanggil
        idleCoroutine = StartCoroutine(IdleTimer());
    }

    private void StopIdleTimer()
    {
        if (idleCoroutine != null)
        {
            StopCoroutine(idleCoroutine);
            idleCoroutine = null;
        }
    }
}
