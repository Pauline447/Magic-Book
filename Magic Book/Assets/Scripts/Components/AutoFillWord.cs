using TMPro;
using UnityEngine;

public class AutoFillWord : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_text;
    private InputPublicationManager m_currentInputPublicationManager;

    private int m_wordId;

    public InputPublicationManager CurrentInputPublicationManager { get => m_currentInputPublicationManager; set => m_currentInputPublicationManager = value; }
    public int WordId { get => m_wordId; set => m_wordId = value; }

    public void OnWordClicked() //Button Event
    {
        CurrentInputPublicationManager.InstanciateTagWithID(WordId);
    }
}
