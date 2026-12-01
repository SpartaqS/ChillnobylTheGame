using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
public class TotalPowerDisplay : MonoBehaviour
{
    [Header("List of TMP_Text objects to display digits (1 object per digit)")]
    [SerializeField] private List<TMP_Text> digits;
    [SerializeField] private int digitCount = 0;
    [SerializeField] private char emptyDigitChar = '0';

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
        ShowString("123");
    }
    
    public void ShowString(string text)
    {
        int index = 0;
        while(index < text.Length && index < digitCount)
        {
            digits[index].text = text[text.Length - index - 1].ToString();
            index++;
        }
        if (index < digitCount)
        {
            for (int i = index; i < digitCount; i++)
            {
                digits[i].text = emptyDigitChar.ToString();
            }

            // fill remaining with '0'
        }
    }
}
