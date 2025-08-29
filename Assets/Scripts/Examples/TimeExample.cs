using UnityEngine;

public class TimeExample : MonoBehaviour
{
    public float inGameTime;
    public float lastTimeAttacked;
    public float comboResetTime = 2;
    public int comboCounter = 0;

    private void Update()
    {
        inGameTime = Time.time;

        if (inGameTime > lastTimeAttacked + comboResetTime)
        {
            Debug.Log("Can reset the combo timer");
        }
        else
        {
            Debug.Log("Cant reset the combo counter, because not enough time has passed!");
        }
    }

    [ContextMenu("Save Attack Time")]
    public void SaveTime()
    {
        lastTimeAttacked = inGameTime;
    }

}
