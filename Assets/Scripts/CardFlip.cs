using UnityEngine;
using UnityEngine.UI;

public class CardFlip : MonoBehaviour
{
    [Header("Card Settings")]
    public int pairID;

    [Header("Card Objects")]
    public GameObject back;
    public GameObject front;

    [Header("References")]
    public GameManager gameManager;
    public Button cardButton;

    private bool isMatched = false;
    private bool isFlipped = false;

    private void Start()
    {
        back.SetActive(true);
        front.SetActive(false);

        isFlipped = false;
        isMatched = false;

        cardButton.interactable = true;
    }

    public void OnCardClicked()
    {
        gameManager.SelectCard(this);
    }

    public void FlipOpen()
    {
        isFlipped = true;
        back.SetActive(false);
        front.SetActive(true);
    }

    public void FlipClose()
    {
        if (isMatched) return;

        isFlipped = false;
        back.SetActive(true);
        front.SetActive(false);
    }

    public void SetMatched()
    {
        isMatched = true;
        isFlipped = true;
        cardButton.interactable = false;
    }

    public bool IsMatched()
    {
        return isMatched;
    }

    public bool IsFlipped()
    {
        return isFlipped;
    }
}
