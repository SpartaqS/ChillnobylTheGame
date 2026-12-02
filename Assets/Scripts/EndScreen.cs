using System;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text endScreenDynamicText;

    public void SetText(string newLossReasonText)
    {
        endScreenDynamicText.SetText(newLossReasonText);
    }

    public void SetVisibility(bool visible)
    {
        // TODO some cool fadeout or sth
        gameObject.SetActive(visible);
    }
}
