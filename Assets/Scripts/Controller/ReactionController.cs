using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReactionController : MonoBehaviour
{
    [Header("Animator")]
    public Animator animator;

    [Header("Reaction Buttons")]
    [SerializeField] private Button playReactionButton;
    [SerializeField] private Button playDialogueButton;

    [Header("Reaction Settings")]
    [SerializeField] private string smileTriggerName;
    [SerializeField] private string sadTriggerName;

    [Header("Dialogue Playback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip dialogueAudioClip;

    [Header("Idle Settings")]
    [SerializeField] private string normalIdleStateName = "Idle";
    [SerializeField] private float transitionToTalkingDelay = 0.3f;
    [SerializeField] private float transitionToNormalDelay = 0.5f;

    private bool isPlaying = false;

    private void Start()
    {
        playReactionButton.onClick.AddListener(PlayReactionSequence);
        playDialogueButton.onClick.AddListener(PlayRecordedDialogue);

        SetButtonsInteractable(true);
    }

    public void PlayReactionSequence()
    {
        if (isPlaying)
            return;

        StartCoroutine(ReactionSequence());
    }

    public void PlayRecordedDialogue()
    {
        if (isPlaying)
        {
            Debug.LogWarning("Already playing dialogue!");
            return;
        }

        StartCoroutine(PlayDialogueSequence());
    }

    private IEnumerator PlayDialogueSequence()
    {
        isPlaying = true;
        SetButtonsInteractable(false);

        animator.SetBool("IsInDialogue", true);
        yield return new WaitForSeconds(transitionToTalkingDelay);

        animator.SetBool("IsTalking", true);
        audioSource.PlayOneShot(dialogueAudioClip);

        yield return new WaitForSeconds(dialogueAudioClip.length);

        animator.SetBool("IsTalking", false);
        yield return new WaitForSeconds(0.3f);

        animator.SetBool("IsInDialogue", false);
        yield return new WaitForSeconds(transitionToNormalDelay);

        isPlaying = false;
        SetButtonsInteractable(true);

    }

    private IEnumerator ReactionSequence()
    {
        isPlaying = true;
        SetButtonsInteractable(false);

        animator.SetTrigger(smileTriggerName);
        yield return WaitForAnimation("Smile");

        animator.SetTrigger(sadTriggerName);
        yield return WaitForAnimation("Sad");

        animator.SetTrigger(smileTriggerName);
        yield return WaitForAnimation("Smile");

        animator.SetTrigger(sadTriggerName);
        yield return WaitForAnimation("Sad");

        animator.CrossFade(normalIdleStateName, transitionToNormalDelay);

        yield return new WaitForSeconds(transitionToNormalDelay);

        isPlaying = false;
        SetButtonsInteractable(true);
    }

    private IEnumerator WaitForAnimation(string stateName)
    {
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
        {
            yield return null;
        }

        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        playReactionButton.interactable = interactable;
        playDialogueButton.interactable = interactable;
    }
}
