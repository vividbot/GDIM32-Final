using System;
using UnityEngine;

public class Quest_Toilet : Quest
{
    
    GameObject plungerPositon;
    UIFillScript UIScript;
   [Header("Task Specific")] 
   [SerializeField] GameObject plungerUIPrefab;
   [SerializeField] AudioClip fartSfx;
    private GameObject plungerUI;
    public override void Start()
    {
    
        base.Start();
        Debug.Log("Toilet Quest is Active");
        plungerPositon = GameObject.Find("Plunger");
        plungerPositon.transform.position = transform.position + new Vector3 (0, 1, 0);    
        UIScript = FindAnyObjectByType<UIFillScript>();
        if(UIScript == null)
        {
            Debug.LogWarning("Plunger Ui Script not founds");
        }
    }
    public override void scoredPoint(int x, string tag)
    {
        base.scoredPoint(x, tag);
        Debug.Log("Times Plunged: " + score);
        if(tagType == tag && UIScript != null)
        {
            UIScript.Add(x);
            audioSource.PlayOneShot(fartSfx);
        }
        else if (UIScript == null)
        {
            Debug.Log("Ui script Null");
        }

        if(score == targetScore)
        {
            Debug.Log("You plunged the Toilet!");
            Locator.Instance.finishQuest(questName);
            Destroy(gameObject);

        }
    }
    public override void UIStart()
    {
        base.UIStart();
        Destroy(uiText);
        if(plungerUIPrefab != null)
        {
            plungerUI = Instantiate(plungerUIPrefab, canvasParent.transform, false);
        }
    }
    public override void UIStop()
    {
        base.UIStop();
        Destroy(plungerUI);
    }


}
