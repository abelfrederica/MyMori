
using UnityEngine;
using TMPro;

public class ChatMessageUI : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text messageText;

    public void SetMessage(string speaker, string message)
    {
        if (nameText != null)
            nameText.text = speaker;

        if (messageText != null)
            messageText.text = message;
    }
}
