using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PetAnimation : MonoBehaviour
{
    public Button exitButton;
    public string homeSceneName = "HomePage";

    public Animator slimeAnimator;
    public TextMeshProUGUI petNameText;

    public Button idleButton;
    public Button happyButton;
    public Button sadButton;
    public Button angryButton;
    public Button cryingButton;
    public Button scaredButton;
    public Button shockedButton;

    public Button[] petSlotButtons;
    public Outline[] petSlotOutlines;
    public string[] petNames = { "Baby Blue Slimy", "Purple Shroomy", "Baby Sproutling" };
    public RuntimeAnimatorController[] petControllers;

    public float afkDelay = 10f;

    private float afkTimer;
    private readonly Color selectedOutlineColor = new Color(0.4f, 0.72f, 0.28f);
    private readonly Color normalOutlineColor = new Color(0.48f, 0.39f, 0.30f);

    void Start()
    {
        if (idleButton != null)
            idleButton.onClick.AddListener(() => OnAnimationButtonClicked("Idle"));
        if (happyButton != null)
            happyButton.onClick.AddListener(() => OnAnimationButtonClicked("Happy"));
        if (sadButton != null)
            sadButton.onClick.AddListener(() => OnAnimationButtonClicked("Sad"));
        if (angryButton != null)
            angryButton.onClick.AddListener(() => OnAnimationButtonClicked("Angry"));
        if (cryingButton != null)
            cryingButton.onClick.AddListener(() => OnAnimationButtonClicked("Crying"));
        if (scaredButton != null)
            scaredButton.onClick.AddListener(() => OnAnimationButtonClicked("Scared"));
        if (shockedButton != null)
            shockedButton.onClick.AddListener(() => OnAnimationButtonClicked("Shocked"));
        
        for (int i = 0; i < petSlotButtons.Length; i++)
        {
            int index = i;
            if (petSlotButtons[index] != null)
                petSlotButtons[index].onClick.AddListener(() => SelectPet(index));
        }

        ResetAfkTimer();
    }

    private bool isExiting = false;

    void Update()
    {
        if (isExiting) return;

        bool hasClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool hasTouched = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        if (hasClicked || hasTouched)
        {
            ResetAfkTimer();
        }
        
        afkTimer += Time.deltaTime;
        
        if (afkTimer >= afkDelay)
        {
            TriggerAnimation("Idle");
            ResetAfkTimer();
        }
    }

    public void ExitToHome()
    {
        isExiting = true;
        SceneManager.LoadScene(homeSceneName);
    }

    void onDestroy()
    {
        if (exitButton != null) exitButton.onClick.RemoveAllListeners();
        if (idleButton != null) idleButton.onClick.RemoveAllListeners();
        if (happyButton != null) happyButton.onClick.RemoveAllListeners();
        if (sadButton != null) sadButton.onClick.RemoveAllListeners();
        if (angryButton != null) angryButton.onClick.RemoveAllListeners();
        if (cryingButton != null) cryingButton.onClick.RemoveAllListeners();
        if (scaredButton != null) scaredButton.onClick.RemoveAllListeners();
        if (shockedButton != null) shockedButton.onClick.RemoveAllListeners();
    }


    public void SelectPet(int index)
    {
        ResetAfkTimer();

        if (petNameText != null && index < petNames.Length)
            petNameText.text = petNames[index];
        if (slimeAnimator != null && index < petControllers.Length && petControllers[index] != null)
        {
            slimeAnimator.runtimeAnimatorController = petControllers[index];
            TriggerAnimation("Idle");
        }

        for (int i = 0; i < petSlotOutlines.Length; i++)
        {
            if (petSlotOutlines[i] != null)
                petSlotOutlines[i].effectColor = (i == index) ? selectedOutlineColor : normalOutlineColor;
        }
    }

    private void OnAnimationButtonClicked(string triggerName)
    {
        ResetAfkTimer();
        TriggerAnimation(triggerName);
    }

    private void ResetAfkTimer()
    {
        afkTimer = 0f;
    }
    public void TriggerAnimation(string triggerName)
    {
        if (slimeAnimator != null)
        {
            slimeAnimator.ResetTrigger("Idle");
            slimeAnimator.ResetTrigger("Happy");
            slimeAnimator.ResetTrigger("Sad");
            slimeAnimator.ResetTrigger("Angry");
            slimeAnimator.ResetTrigger("Crying");
            slimeAnimator.ResetTrigger("Scared");
            slimeAnimator.ResetTrigger("Shocked");

            slimeAnimator.SetTrigger(triggerName);
        }
    }
}
