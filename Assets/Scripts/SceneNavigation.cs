
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    // =================================
    // MAIN FUNCTION
    // =================================

    public void LoadScene(string sceneName)
    {
        Debug.Log("Attempting to load: " + sceneName);

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Scene name is empty!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "Scene not found in Build Profile: " + sceneName
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    // =================================
    // INITIAL FLOW
    // =================================

    public void GoToLogin() => LoadScene("LoginPage");

    public void GoToEgg() => LoadScene("EggPage");

    public void GoToFirstPet() => LoadScene("FirstPet");

    public void GoToHome() => LoadScene("HomePage");


    // =================================
    // MAIN MENU
    // =================================

    public void GoToChat() => LoadScene("ChatPage");

    public void GoToFood() => LoadScene("FoodPage");

    public void GoToMission()
        => LoadScene("MissionDailyPage");

    public void GoToMissionDaily()
        => LoadScene("MissionDailyPage");

    public void GoToMissionWeekly()
        => LoadScene("MissionWeeklyPage");

    public void GoToCollection()
        => LoadScene("CollectionPage");

    public void GoToAnimation()
        => LoadScene("AnimationPage");

    public void GoToCosmetics()
        => LoadScene("CosmeticsPage");

    public void GoToShop()
        => LoadScene("ShopPage");


    // =================================
    // STORY
    // =================================

    public void GoToChapter() => LoadScene("ChapterPage");

    public void GoToStory() => LoadScene("StoryPage");

    public void GoToOptionA() => LoadScene("OptionAPage");

    public void GoToOptionB() => LoadScene("OptionBPage");

    public void GoToOptionC() => LoadScene("OptionCPage");

    public void GoToStoryOptionC()
    => LoadScene("StoryOptionCPage");

    // =================================
    // MEMORY GAME
    // =================================

    public void GoToMemoryOpen()
        => LoadScene("MemoryGameOpenPage");

    public void GoToMemoryClosed()
        => LoadScene("MemoryGameClosedPage");

    public void GoToQuitConfirmMemory()
        => LoadScene("QuitConfirmMemoryPage");


    // =================================
    // SKIP CONFIRMATION
    // =================================

    public void GoToSkipConfirmation()
        => LoadScene("SkipConfirmation");


    // =================================
    // BACK BUTTON
    // =================================

    public void BackToHome()
        => LoadScene("HomePage");

    public void BackToChapter()
        => LoadScene("ChapterPage");

    public void BackToStory()
        => LoadScene("StoryPage");

    public void BackToMissionDaily()
        => LoadScene("MissionDailyPage");

    public void BackToMissionWeekly()
        => LoadScene("MissionWeeklyPage");

    public void BackToMemoryOpen()
        => LoadScene("MemoryGameOpenPage");

    public void BackToMemoryClosed()
        => LoadScene("MemoryGameClosedPage");
}
