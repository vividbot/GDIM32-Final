using System;
using UnityEngine;

public class Quest_Toilet : Quest
{

    GameObject plungerPositon;
    UIFillScript UIFillScript;
    [SerializeField] GameObject plungerUIPrefab;
    private GameObject plungerUI;
    public override void Start()
    {
        UIFillScript = GetComponent<UIFillScript>();
        base.Start();
        Debug.Log("Toilet Quest is Active");
        plungerPositon = GameObject.Find("Plunger");
        plungerPositon.transform.position = transform.position + new Vector3 (0, 1, 0);
    }
    public override void scoredPoint(int x, string tag)
    {
        base.scoredPoint(x, tag);
        Debug.Log("Times Plunged: " + score);
        if(tagType == tag && UIFillScript != null)
        {
            UIFillScript.Add(x);
        }
        else if (UIFillScript == null)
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
