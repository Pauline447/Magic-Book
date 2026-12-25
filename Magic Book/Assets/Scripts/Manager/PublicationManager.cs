using System.Collections;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class PublicationManager : MonoBehaviour
{
    [SerializeField] private Transform m_parentAutofill;
    [SerializeField] private ScrollRect m_scrollableWindow;
    [SerializeField] private TextMeshProUGUI m_message;
    [SerializeField] private float m_textSpeed = 10f;

    private static PublicationManager instance;

    private bool m_isTyping;
    private Coroutine m_typeDialogueRoutine;


    private const float MAX_TYPE_TIME = 0.1f;
    public Transform ParentAutofill { get => m_parentAutofill; set => m_parentAutofill = value; }
    public static PublicationManager Instance
    {
        get
        {
            if (instance == null)
            {
                Debug.LogError("PublicationManager  is null");
            }

            return instance;
        }
    }
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one PublicationManager in the scene!");
        }

        instance = this;

        ClearMessage();
    }

    public void StopScrolling()
    {
        m_scrollableWindow.vertical = false;
    }
    public void StartScrolling()
    {
        m_scrollableWindow.vertical = true;
    }

    public void EnterMessage(string text)
    {
        if (!m_isTyping)
            m_typeDialogueRoutine = StartCoroutine(TypeDialogueText(text));
    }


    private void ClearMessage()
    {
        m_message.text = string.Empty;
    }

#region Coroutines
    private IEnumerator TypeDialogueText(string text)
    {

        m_message.maxVisibleCharacters = 0;

        m_isTyping = true;


        m_message.text = text;
        m_message.ForceMeshUpdate();
        m_message.maxVisibleCharacters = 0;


        int totalVisibleCharacters = m_message.textInfo.characterCount;

        for (int i = 0; i < totalVisibleCharacters; i++)
        {
            m_message.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(MAX_TYPE_TIME / m_textSpeed);
        }

        m_isTyping = false;
    }
#endregion
}
