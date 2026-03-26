using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{

    //Variables for bars
    public Slider slider;
    public Gradient gradient;
    public Image fill;

    public float value;

    //Function for setting max stat value
    public void SetMaxValue(float value)
    {
        this.value = value;
        slider.maxValue = value;
        slider.value = value;

        //changes color of the bar according to stat value
        fill.color = gradient.Evaluate(1f);
        
    }

    //Fuction sets actual value of the stat
    public void SetValue(float value)
    {
        value = Mathf.Clamp(value, 0, slider.maxValue);
        this.value = value;
        slider.value = (int)value;

        //changes color of the bar according to stat value
        fill.color = gradient.Evaluate(slider.normalizedValue);
    }



}



