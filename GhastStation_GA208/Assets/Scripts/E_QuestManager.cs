using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class E_QuestManager : MonoBehaviour
{
    int questsCompleted;
    [SerializeField] int questsToWin;
    [SerializeField] TextMeshProUGUI questListText;
    [SerializeField] GameObject shiftOverText;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip endTaskSfx;
    

    List<string> questList = new List<string>();
    void Start()
    {
        questListText.text = "";
        questsCompleted = 0;
        Locator.Instance.newQuestStarted += TriggerQuest;
        Locator.Instance.questCompleted += CompleteQuest;
    }

    void Update()
    {
        if(questsCompleted >= questsToWin && Input.GetKeyDown("x"))
        {
            // UnityEditor.EditorApplication.isPlaying = false;
            SceneManager.LoadScene("EndScreen");
        }
    }

    // Update is called once per frame
    void TriggerQuest(GameObject questType, Transform questLocation)
    {
        
        Instantiate(questType, questLocation.position, questLocation.rotation);
        Debug.Log("Quest Started");

    }
    public void CompleteQuest(string questName)
    {
        audioSource.PlayOneShot(endTaskSfx);
        questsCompleted += 1;
        // Debug.Log("You completed - " + questName);
        questList.Add(questName);
        questListText.text = string.Join("\n", questList);
        Debug.Log("Completed quest list updated, quests completed - " + questList.Count);
        foreach(var x in questList)
        {
            Debug.Log(x.ToString());
        }

        if(questsCompleted >= questsToWin)
        {
            Debug.Log("Your shift is over!");
            shiftOverText.SetActive(true);
            
        }
    }
}
