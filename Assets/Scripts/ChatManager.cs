
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ChatManager : MonoBehaviour
{
    [Header("Input")]
    public TMP_InputField messageInput;
    public Button sendButton;

    [Header("Chat History")]
    public Transform chatContent;
    public ScrollRect chatScrollRect;

    [Header("Message Prefabs")]
    public GameObject playerMessagePrefab;
    public GameObject petMessagePrefab;

    void Start()
    {
        sendButton.onClick.AddListener(SendMessage);
    }

    public void SendMessage()
    {
        string message = messageInput.text.Trim();

        if (string.IsNullOrEmpty(message))
            return;

        // Tampilkan pesan pemain
        CreateMessage(message, true);

        messageInput.text = "";

        // Balasan sementara untuk testing
        StartCoroutine(ShowPetReply());
    }

    IEnumerator ShowPetReply()
    {
        yield return new WaitForSeconds(1f);

        CreateMessage(
            "Hiii! Senang ngobrol sama kamu! ♡",
            false
        );
    }

    void CreateMessage(string message, bool isPlayer)
    {
        GameObject prefab = isPlayer
            ? playerMessagePrefab
            : petMessagePrefab;

        GameObject bubble = Instantiate(prefab, chatContent);

        TMP_Text text =
            bubble.GetComponentInChildren<TMP_Text>();

        if (text != null)
            text.text = message;

        Canvas.ForceUpdateCanvases();

        if (chatScrollRect != null)
            chatScrollRect.verticalNormalizedPosition = 0f;
    }

    void OnDestroy()
    {
        if (sendButton != null)
            sendButton.onClick.RemoveListener(SendMessage);
    }
}
