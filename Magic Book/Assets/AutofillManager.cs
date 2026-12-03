using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AutofillManager : MonoBehaviour
{
    [SerializeField] private GameObject m_wordPrefab;
    [SerializeField] private Transform m_wordParent;


    private string[] possibleWords;

    private GameObject m_word;

    private InputPublicationManager m_currentInputPublicationManager;
    public InputPublicationManager CurrentInputPublicationManager { get => m_currentInputPublicationManager; set => m_currentInputPublicationManager = value; }
    public string[] PossibleWords { get => possibleWords; set => possibleWords = value; }

    public void InstanciateWords(string input)
    {
        m_word = Instantiate(m_wordPrefab, m_wordParent);
        m_word.GetComponentInChildren<TextMeshProUGUI>().text = input;
        m_word.GetComponent<AutoFillWord>().CurrentInputPublicationManager = CurrentInputPublicationManager;
    }

    public void ClearWords()
    {
        foreach (Transform child in m_wordParent)
        {
            Destroy(child.gameObject);
        }
    }
}
