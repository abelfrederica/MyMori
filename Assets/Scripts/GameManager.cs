
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float mismatchDelay = 1f;

    [Header("UI")]
    public TMP_Text movesText;

    private List<CardFlip> selectedCards = new List<CardFlip>();

    private int moves = 0;
    private bool canSelect = true;

    public void SelectCard(CardFlip selectedCard)
    {
        if (!canSelect) return;
        if (selectedCard.IsMatched()) return;
        if (selectedCard.IsFlipped()) return;

        selectedCard.FlipOpen();
        selectedCards.Add(selectedCard);

        if (selectedCards.Count == 3)
        {
            moves++;
            UpdateMovesUI();

            StartCoroutine(CheckMatch());
        }
    }

    private IEnumerator CheckMatch()
    {
        canSelect = false;

        int firstID = selectedCards[0].pairID;
        bool isMatch = true;

        foreach (CardFlip card in selectedCards)
        {
            if (card.pairID != firstID)
            {
                isMatch = false;
                break;
            }
        }

        if (isMatch)
        {
            foreach (CardFlip card in selectedCards)
            {
                card.SetMatched();
            }
        }
        else
        {
            yield return new WaitForSeconds(mismatchDelay);

            foreach (CardFlip card in selectedCards)
            {
                card.FlipClose();
            }
        }

        selectedCards.Clear();
        canSelect = true;
    }

    private void UpdateMovesUI()
    {
        if (movesText != null)
        {
            movesText.text = moves.ToString();
        }
    }
}
