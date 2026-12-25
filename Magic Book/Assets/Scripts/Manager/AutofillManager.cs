using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AutofillManager : MonoBehaviour
{
    [SerializeField] private GameObject m_wordPrefab;
    [SerializeField] private Transform m_wordParent;


    private string[] possibleWords;

    private GameObject m_word;
    private List<GameObject> m_prefabsSuggestions;

    private InputPublicationManager m_currentInputPublicationManager;
    public InputPublicationManager CurrentInputPublicationManager { get => m_currentInputPublicationManager; set => m_currentInputPublicationManager = value; }
    public string[] PossibleWords { get => possibleWords; set => possibleWords = value; }
    public List<GameObject> PrefabsSuggestions { get => m_prefabsSuggestions; set => m_prefabsSuggestions = value; }

    private void Awake()
    {
        PrefabsSuggestions = new List<GameObject>();
    }
    public void InstanciateWords(string input, int id)
    {
        m_word = Instantiate(m_wordPrefab, m_wordParent);
        m_word.GetComponentInChildren<TextMeshProUGUI>().text = input;
        m_word.GetComponent<AutoFillWord>().CurrentInputPublicationManager = CurrentInputPublicationManager;
        m_word.GetComponent<AutoFillWord>().WordId = id;
        PrefabsSuggestions.Add(m_word);
    }

    public void ClearWords()
    {
        foreach (Transform child in m_wordParent)
        {
            PrefabsSuggestions.Remove(child.gameObject);
            Destroy(child.gameObject);
        }
    }
}
