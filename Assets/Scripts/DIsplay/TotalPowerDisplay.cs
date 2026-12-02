using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
public class TotalPowerDisplay : MonoBehaviour
{
    [Header("List of TMP_Text objects to display digits (1 object per digit)")]
    [SerializeField] private List<PowerDisplayDigit> digits;
    [SerializeField] private int digitCount = 0;
    [SerializeField] private char emptyDigitChar = '0';
    private Reactor reactor;


    private void OnValidate()
    {
        digitCount = digits.Count;
        if (digitCount < 1)
        {
            Debug.LogError("No digit objects assigned!");
        }
    }
    private void Awake()
    {
        reactor = FindFirstObjectByType<Reactor>();
    }

    private void Update()
    {
        float currentPower = reactor.GetCurrentPower();
        ShowString(currentPower.ToString("0"));
    }
    
    public void ShowString(string text)
    {
        int index = 0;
        while(index < text.Length && index < digitCount)
        {
            digits[index].SetValue(text[text.Length - index - 1].ToString());
            index++;
        }
        if (index < digitCount)
        {
            for (int i = index; i < digitCount; i++)
            {
                digits[i].SetValue(emptyDigitChar.ToString());
            }

            // fill remaining with '0'
        }
    }
}
