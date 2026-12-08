using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InputPublicationManager : MonoBehaviour
{
    [SerializeField] private GameObject m_autoFillPrefab;
    [SerializeField] private Transform m_positionAutofill;
    [SerializeField] private GameObject m_tagPrefab;
    [SerializeField] private Transform m_parentTag;
    [SerializeField] private TextAsset m_textAssetData;

    private string[] m_validWords;
    private GameObject m_autoFill;
    private GameObject m_tag;
    private Transform m_parentAutoFill;

    private bool m_once = false;

    private void Start()
    {
        m_parentAutoFill = PublicationManager.Instance.ParentAutofill;

        ReadCSV();
    }

    private void OnEnable()
    {
        PlayerController.Instance.OnEnter += EnterEntry;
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
        if(m_once)
        {
            return;
        }
        m_once = true;

        m_autoFill = Instantiate(m_autoFillPrefab, m_parentAutoFill);
        m_autoFill.GetComponent<AutofillManager>().PossibleWords = m_validWords;
        m_autoFill.GetComponent<AutofillManager>().CurrentInputPublicationManager = this;
        m_parentAutoFill.position = m_positionAutofill.position;

    }

    public void InstanciateWords(string input)
    {
        m_autoFill.GetComponent<AutofillManager>().InstanciateWords(input);
    }

    public void InstanciateTag(string text)
    {
        m_tag = Instantiate(m_tagPrefab, m_parentTag);
        m_tag.GetComponent<TextMeshProUGUI>().text = text;
    }

    public void OnDeselect()
    {
        m_once = false;
    }

    private void EnterEntry()
    {
        //Instanciate Tag with current Text
        if (GetComponentInChildren<TMP_InputField>().text == "") return;

        InstanciateTag(GetComponentInChildren<TMP_InputField>().text);
        GetComponentInChildren<TMP_InputField>().text = "";
    }
}
