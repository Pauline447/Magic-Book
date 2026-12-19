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

    private string[] m_validWords;
    private GameObject m_autoFill;
    private GameObject m_tag;
    private Transform m_parentAutoFill;

    private bool m_once = false;
    private bool m_enteredSelection = false;
    private Button m_currentlySelectedButton;
    private int currentSelection = 0;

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
        GetComponentInChildren<TMP_InputField>().text = "";
        //Destory Autofill
        Destroy(m_autoFill);
        m_once = false;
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

        InstanciateTag(GetComponentInChildren<TMP_InputField>().text);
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
