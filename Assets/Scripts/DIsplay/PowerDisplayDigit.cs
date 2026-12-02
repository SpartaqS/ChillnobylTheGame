using UnityEngine;
using TMPro;
using System;

public class PowerDisplayDigit : MonoBehaviour
{
    private static readonly int SpinDownHash = Animator.StringToHash("SpinDown");
    private static readonly int SpinUpHash = Animator.StringToHash("SpinUp");
    int currentDigit = 0;
    [SerializeField] private GameObject currentTextObj;
    [SerializeField] private GameObject previousTextObj;
    [SerializeField] private GameObject nextTextObj;

    private TMP_Text currentText;
    private TMP_Text previousText;
    private TMP_Text nextText;


    [SerializeField] private Animator animations;

    public void Awake()
    {
        currentDigit = 0;
        currentText = currentTextObj.GetComponent<TMP_Text>();
        previousText = previousTextObj.GetComponent<TMP_Text>();
        nextText = nextTextObj.GetComponent<TMP_Text>();

        currentText.text = currentDigit.ToString();
    }

    public void SetValue(string newValue)
    {
        int newDigit = int.Parse(newValue);
        if (newDigit == currentDigit)
            return;

        if (newDigit > currentDigit || (currentDigit == 9) && newDigit < 4)
        {
            nextText.text = newDigit.ToString();
            animations.SetBool(SpinDownHash, true);
            // spin down (to move to higher number)
        }
        else// (newDigit < currenDigit)
        {
            // spin up (to move to lower number)
            previousText.text = newDigit.ToString();
            animations.SetBool(SpinUpHash, true);
            
        }

        currentDigit = newDigit;
    }

    public void FinishSpinning()
    {
        // set current digit and reset all moving parts
        currentText.text = currentDigit.ToString();
        animations.SetBool(SpinUpHash, false);
        animations.SetBool(SpinDownHash, false);
    }
}
