using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InputPublicationManager : MonoBehaviour
{
    [SerializeField] private GameObject m_autoFillPrefab;
    [SerializeField] private Transform m_parentAutoFill;
    [SerializeField] private TextAsset m_textAssetData;
    private string[] m_validWords;

    private GameObject m_autoFill;

    private void Start()
    {
        ReadCSV();
    }
    void ReadCSV()
    {
        m_validWords = m_textAssetData.text.Split(new string[] { "\n" }, StringSplitOptions.None);
    }

    public void CompareWordsToOutput(string input)
    {
        var results = m_validWords.Where(word =>
            word.StartsWith(input, StringComparison.OrdinalIgnoreCase));

        m_autoFill.GetComponent<AutofillManager>().ClearWords();
        
        foreach (string word in results)
        {
            InstanciateWords(word);
        }
    }

    public void InstantiateAutoFill() //InputField Event
    {
        m_autoFill = Instantiate(m_autoFillPrefab, m_parentAutoFill);
        m_autoFill.GetComponent<AutofillManager>().PossibleWords = m_validWords;
    }

    public void InstanciateWords(string input)
    {
        m_autoFill.GetComponent<AutofillManager>().InstanciateWords(input);
    }
}
