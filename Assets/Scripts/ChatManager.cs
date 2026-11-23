
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    [Header("Backend")]
    public string backendURL = "http://127.0.0.1:5000/chat";

    [Header("Chat UI")]
    public TMP_InputField chatInput;
    public Button sendButton;
    public Transform chatContent;
    public ScrollRect chatScroll;

    [Header("Message Prefabs")]
    public ChatMessageUI playerMessagePrefab;
    public ChatMessageUI petMessagePrefab;

    [Header("Pet Animation")]
    public Animator petAnimator;

    private bool isSending = false;

    [System.Serializable]
    public class ChatRequest
    {
        public string message;
    }

    [System.Serializable]
    public class ChatResponse
    {
        public string reply;
        public string emotion;
        public string error;
    }

    private void Start()
    {
        Debug.Log("ChatManager berhasil dijalankan!");

        // Check UI references
        if (chatInput == null)
            Debug.LogError("Chat Input belum dihubungkan!");

        if (sendButton == null)
            Debug.LogError("Send Button belum dihubungkan!");

        if (chatContent == null)
            Debug.LogError("Chat Content belum dihubungkan!");

        if (playerMessagePrefab == null)
            Debug.LogError("Player Message Prefab belum dihubungkan!");

        if (petMessagePrefab == null)
            Debug.LogError("Pet Message Prefab belum dihubungkan!");

        // Register send button
        if (sendButton != null)
        {
            sendButton.onClick.RemoveListener(SendMessage);
            sendButton.onClick.AddListener(SendMessage);

            Debug.Log("Tombol Paw berhasil dihubungkan!");
        }
    }

    public void SendMessage()
    {
        Debug.Log("TOMBOL PAW BERHASIL DIKLIK!");

        if (isSending)
        {
            Debug.LogWarning("Pesan sebelumnya masih diproses.");
            return;
        }

        if (chatInput == null)
        {
            Debug.LogError("Chat Input tidak ditemukan!");
            return;
        }

        string message = chatInput.text.Trim();

        if (string.IsNullOrEmpty(message))
        {
            Debug.LogWarning("Pesan masih kosong!");
            return;
        }

        Debug.Log("Pesan pemain: " + message);

        // Display player message
        AddMessage(playerMessagePrefab, "Me", message);

        // Clear input
        chatInput.text = "";

        // Send to Gemini backend
        StartCoroutine(SendToBackend(message));
    }

    private IEnumerator SendToBackend(string message)
    {
        isSending = true;

        if (sendButton != null)
            sendButton.interactable = false;

        Debug.Log("Mengirim pesan ke Gemini...");

        ChatRequest data = new ChatRequest();
        data.message = message;

        string json = JsonUtility.ToJson(data);

        using (UnityWebRequest request = new UnityWebRequest(
            backendURL, "POST"))
        {
            byte[] bodyRaw =
                System.Text.Encoding.UTF8.GetBytes(json);

            request.uploadHandler =
                new UploadHandlerRaw(bodyRaw);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Respons Gemini diterima!");
                Debug.Log("Response JSON: " +
                    request.downloadHandler.text);

                ChatResponse response =
                    JsonUtility.FromJson<ChatResponse>(
                        request.downloadHandler.text);

                if (response != null &&
                    !string.IsNullOrEmpty(response.reply))
                {
                    AddMessage(
                        petMessagePrefab,
                        "Mori",
                        response.reply
                    );

                    Debug.Log("Balasan Slimy: " + response.reply);
                    Debug.Log("Emotion: " + response.emotion);

                    PlayPetEmotion(response.emotion);
                }
                else
                {
                    Debug.LogError("Respons Gemini tidak memiliki reply yang valid!");
                }
            }
            else
            {
                Debug.LogError(
                    "Chat Error: " + request.error +
                    "\nResponse: " + request.downloadHandler.text
                );

                AddMessage(
                    petMessagePrefab,
                    "Mori",
                    "Oops! I can't connect right now. Please try again!"
                );
            }
        }

        isSending = false;

        if (sendButton != null)
            sendButton.interactable = true;

        Debug.Log("Proses chat selesai!");
    }

    private void AddMessage(
        ChatMessageUI prefab,
        string speaker,
        string message)
    {
        if (prefab == null)
        {
            Debug.LogError("Message Prefab tidak ditemukan!");
            return;
        }

        if (chatContent == null)
        {
            Debug.LogError("Chat Content tidak ditemukan!");
            return;
        }

        ChatMessageUI newMessage =
            Instantiate(prefab, chatContent);

        newMessage.SetMessage(speaker, message);

        Debug.Log("Pesan berhasil ditampilkan: " + speaker);

        Canvas.ForceUpdateCanvases();

        if (chatScroll != null)
            chatScroll.verticalNormalizedPosition = 0f;
    }

    private void PlayPetEmotion(string emotion)
    {
        if (petAnimator == null)
        {
            Debug.LogWarning("Pet Animator belum dihubungkan.");
            return;
        }

        if (string.IsNullOrEmpty(emotion))
        {
            Debug.LogWarning("Emotion kosong.");
            return;
        }

        // Reset all existing triggers
        foreach (AnimatorControllerParameter parameter
            in petAnimator.parameters)
        {
            if (parameter.type ==
                AnimatorControllerParameterType.Trigger)
            {
                petAnimator.ResetTrigger(parameter.name);
            }
        }

        // Activate matching emotion trigger
        foreach (AnimatorControllerParameter parameter
            in petAnimator.parameters)
        {
            if (parameter.type ==
                    AnimatorControllerParameterType.Trigger
                && parameter.name == emotion)
            {
                petAnimator.SetTrigger(emotion);

                Debug.Log("Slimy memainkan animasi: " + emotion);
                return;
            }
        }

        Debug.LogWarning(
            "Animator belum memiliki Trigger: " + emotion
        );
    }
}
