using UnityEngine.UI;
using UnityEngine;

public class UIFillScript : MonoBehaviour
{
    [SerializeField] int maxValue;
    [SerializeField] Image fill;

    private int currentValue;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentValue = 0;
        fill.fillAmount = 0;
    }
    public void Add(int i)
    {
        Debug.Log("Added Value to slider");
        currentValue += i;

        if(currentValue > maxValue)
        {
            currentValue = maxValue;
        }
        fill.fillAmount = (float)currentValue / maxValue;
    }
}
