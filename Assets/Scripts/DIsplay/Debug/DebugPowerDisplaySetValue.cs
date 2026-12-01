using UnityEngine;

public class DebugPowerDisplaySetValue : MonoBehaviour
{
    [SerializeField] TotalPowerDisplay totalPowerDisplay;
    [SerializeField] string totalPowerDisplayString = "1234";

    [ContextMenu("Show string on connected Power Display")]
    public void SetString()
    {
        totalPowerDisplay.ShowString(totalPowerDisplayString);
    }
}
