using UnityEngine;

public class Quest_Rat : Quest
{
    [SerializeField] int ratQuantity; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        score = ratQuantity;
        Locator.Instance.objectCountUpdate += scoredPoint;
        UIStart();
        Debug.Log("Starting Score" + score);
        Debug.Log("Rat Quest started");
    }

    public override void scoredPoint(int x, string tag)
    {
        base.scoredPoint(x, tag);
        Debug.Log("Current Rat Count - " + score);

        if(score <= targetScore)
        {
            Debug.Log("Rat quest complete");
            Locator.Instance.finishQuest(questName);
            Destroy(gameObject);
        }
        

    }

    

}
