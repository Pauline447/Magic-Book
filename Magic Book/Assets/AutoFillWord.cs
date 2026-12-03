using TMPro;
using UnityEngine;

public class AutoFillWord : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_text;
    private InputPublicationManager m_currentInputPublicationManager;

    public InputPublicationManager CurrentInputPublicationManager { get => m_currentInputPublicationManager; set => m_currentInputPublicationManager = value; }

    public void OnWordClicked() //Button Event
    {
        CurrentInputPublicationManager.InstanciateTag(m_text.text);
    }
}
