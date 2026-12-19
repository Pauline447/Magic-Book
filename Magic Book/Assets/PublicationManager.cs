using UnityEngine;
using UnityEngine.UI;

public class PublicationManager : MonoBehaviour
{
    [SerializeField] private Transform m_parentAutofill;
    [SerializeField] private ScrollRect m_scrollableWindow;
    private static PublicationManager instance;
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
    }

    public void StopScrolling()
    {
        m_scrollableWindow.vertical = false;
    }
    public void StartScrolling()
    {
        m_scrollableWindow.vertical = true;
    }
}
