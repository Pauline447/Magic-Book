using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Windows;

public class InputPublicationManager : MonoBehaviour
{
    [SerializeField] private GameObject m_autoFillPrefab;
    [SerializeField] private Transform m_positionAutofill;
    [SerializeField] private GameObject m_tagPrefab;
    [SerializeField] private Transform m_parentTag;
    [SerializeField] private TextAsset m_textAssetData;

    private GameObject m_autoFill;
    private GameObject m_tag;
    private int m_maxCapacity = 12;
    private int m_numberOfWords = 0;
    private Transform m_parentAutoFill;

    private bool m_once = false;
    private bool m_enteredSelection = false;
    private Button m_currentlySelectedButton;
    private int currentSelection = 0;

    Dictionary<int, string> m_validWords = new();
    Dictionary<int, string> m_enteredWords = new();

    private string m_messageAlreadyEntered = "You've entered this already.";

    private void Start()
    {
        m_parentAutoFill = PublicationManager.Instance.ParentAutofill;

        ReadCSV();
    }

    private void OnEnable()
    {
        PlayerController.Instance.OnInteract += Interact;
        PlayerController.Instance.OnEnter += EnterEntry;
        PlayerController.Instance.OnDown += NavigateDown;
        PlayerController.Instance.OnUp += NavigateUp;
    }

    void ReadCSV()
    {
        foreach (var line in m_textAssetData.text.Split('\n'))
        {

            var parts = line.Trim().Split(',');

            if (parts.Length >= 2 && int.TryParse(parts[0], out int id))
            {
                m_validWords[id] = parts[1];
            }
        }

    }

    public void CompareWordsToOutput(string input)
    {
        if(m_autoFill == null) return;

        var results = m_validWords.Where(word =>
        word.Value.StartsWith(input, StringComparison.OrdinalIgnoreCase));

        m_autoFill.GetComponent<AutofillManager>().ClearWords();

        foreach (var word in results)
        {
            InstanciateWords(word.Value, word.Key);
        }
    }

    public void InstantiateAutoFill() //InputField Event
    {
        if (m_once)
        {
            return;
        }
        m_once = true;

        m_autoFill = Instantiate(m_autoFillPrefab, m_parentAutoFill);
        m_autoFill.GetComponent<AutofillManager>().PossibleWords = m_validWords.Values.ToArray();
        m_autoFill.GetComponent<AutofillManager>().CurrentInputPublicationManager = this;
        m_parentAutoFill.position = m_positionAutofill.position;
    }

    public void InstanciateWords(string input, int id)
    {
       m_autoFill.GetComponent<AutofillManager>().InstanciateWords(input, id);
    }

    public void InstanciateTagWithID (int id)
    {
        if (m_enteredWords.ContainsKey(id))
        {
            PublicationManager.Instance.EnterMessage(m_messageAlreadyEntered);
            return;
        }

        m_enteredWords.Add(id, m_validWords[id]);

        m_tag = Instantiate(m_tagPrefab, m_parentTag);
        m_tag.GetComponentInChildren<TextMeshProUGUI>().text = m_validWords[id];
        GetComponentInChildren<TMP_InputField>().text = "";
        //Destory Autofill
        Destroy(m_autoFill);
        m_once = false;
            
        m_numberOfWords++;

        if (m_numberOfWords >= m_maxCapacity)
        {
            GetComponentInChildren<TMP_InputField>().interactable = false;
        }
    }
    public void InstanciateTagWithText (string text)
    {
        if (m_validWords.Values.Any(x =>
            string.Equals(x, text, StringComparison.OrdinalIgnoreCase)))
        {
            PublicationManager.Instance.EnterMessage(m_messageAlreadyEntered);
            return;
        }

        if (m_validWords.ContainsValue(text))
        {
            var entry = m_validWords.FirstOrDefault(x => x.Value == text);
            m_enteredWords.Add(entry.Key, entry.Value);
        }
        else
        {
            //Create a new Key, that is the last key (the keys are Sequential numbers) +1
            int newID = m_validWords.Keys.Max() + 1;
            m_enteredWords.Add(newID, text);
        }


        m_tag = Instantiate(m_tagPrefab, m_parentTag);
        m_tag.GetComponentInChildren<TextMeshProUGUI>().text = text;
        GetComponentInChildren<TMP_InputField>().text = "";
        //Destory Autofill
        Destroy(m_autoFill);
        m_once = false;
            
        m_numberOfWords++;

        if (m_numberOfWords >= m_maxCapacity)
        {
            GetComponentInChildren<TMP_InputField>().interactable = false;
        }
    }

    public void OnDeselect()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        //GetComponentInChildren<TMP_InputField>().text = ""; commented out so player doesn't loose process
        Destroy(m_autoFill);
        UnlockScrollView();
        m_once = false;
    }

    public void LockScrollView() //Event when entering interaction window
    {
        PublicationManager.Instance.StopScrolling();
    }
    public void UnlockScrollView() //Event when exiting interaction window
    {
        PublicationManager.Instance.StartScrolling();
    }

    private void EnterEntry()
    {
        if (m_enteredSelection) 
        {
            m_currentlySelectedButton.onClick.Invoke();
            return;
        };

        //Instanciate Tag with current Text
        if (GetComponentInChildren<TMP_InputField>().text == "") return;

        InstanciateTagWithText(GetComponentInChildren<TMP_InputField>().text);
        GetComponentInChildren<TMP_InputField>().text = "";
        Destroy(m_autoFill);
        m_once = false;
    }

    private void NavigateDown()
    {
        if (m_autoFill == null) return;

        List<GameObject> buttons = m_autoFill.GetComponent<AutofillManager>().PrefabsSuggestions;

        if (buttons.Count == 0) return;

        if (!m_enteredSelection)
        {
            //check List of buttons if at least one there -> select that button
            

            EventSystem.current.sendNavigationEvents = false;
            currentSelection = 0;
            buttons[currentSelection].GetComponent<Button>().Select();
            m_currentlySelectedButton = buttons[currentSelection].GetComponent<Button>();
            m_enteredSelection = true;
        }
        else
        {
            if (buttons.Count > currentSelection+1)
            {
                currentSelection++;
                buttons[currentSelection].GetComponent<Button>().Select();
                m_currentlySelectedButton = buttons[currentSelection].GetComponent<Button>();
            }
        }
        
    }

    private void NavigateUp()
    {
        if (!m_enteredSelection) return;

        if (m_autoFill == null) return;

        List<GameObject> buttons = m_autoFill.GetComponent<AutofillManager>().PrefabsSuggestions;

        if (buttons.Count == 0) return;

        if (currentSelection !=0)
        {
            currentSelection--;
            buttons[currentSelection].GetComponent<Button>().Select();
            m_currentlySelectedButton = buttons[currentSelection].GetComponent<Button>();
        }
    }
    private void Interact()
    {
        if(m_enteredSelection)
        {
            EventSystem.current.SetSelectedGameObject(null);
            m_currentlySelectedButton = null;
            m_enteredSelection =false;
        }
    }
}
