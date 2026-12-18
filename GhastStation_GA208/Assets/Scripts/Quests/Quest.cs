using UnityEngine;
using TMPro;


public class Quest : MonoBehaviour
{
    protected int score;

    [Header("Basic Quest Paramaters")]
    [SerializeField] protected int targetScore;
    [SerializeField] protected string questName;
    [SerializeField] protected string tagType;
    [Header("Quest UI Paramaters")]
    [SerializeField] protected TextMeshProUGUI uiTextPreFab;
    protected TextMeshProUGUI uiText;
    [SerializeField] protected string questText;
    protected GameObject canvasParent;

    [Header(" Audio ")]
    [SerializeField] protected AudioClip taksStartedSFX;
    protected AudioSource audioSource;
    public virtual void Start()
    {
        score = 0;
        Locator.Instance.objectCountUpdate += scoredPoint;
        UIStart();
        audioSource = GetComponent<AudioSource>();
        Debug.Log("Starting Score" + score);
        audioSource.PlayOneShot(taksStartedSFX);
        
        //Audio cues

    }

    // Update is called once per frame
    public virtual void scoredPoint(int x, string tag)
    {
        if(tagType == tag)
        {
            score += x;
            
            uiText.text = questText + " " + score;

        }
        // Ovveride logic depending on what you want to do with each method paramater. 
        
    }

    public virtual void UIStart()
    {
        //Instantiates whatever UI Text or UI prefab is needed for each quest
        //Can Be overridden if there are specific things needed to be done (IE Plunger quest has some sort of health bar thing)
        canvasParent = GameObject.FindWithTag("Canvas");
        if(uiTextPreFab != null)
        {
            uiText = Instantiate(uiTextPreFab, canvasParent.transform, false);
            uiText.text = questText + " " + score;
        }
        // Instantiate(uiText, canvasParent, false);
  
    }
    public virtual void UIStop()
    {
        if(uiText != null)
        {
            Destroy(uiText);            
        }

        //Removes UI From Canvas once Task is complete and script is Disabled
    }
    public virtual void OnDisable()
    {

        Locator.Instance.objectCountUpdate -= scoredPoint;
        UIStop();

    }




}
