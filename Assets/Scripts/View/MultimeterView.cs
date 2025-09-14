using TMPro;
using UnityEngine;

public class MultimeterView : MonoBehaviour
{
    public TextMeshProUGUI display3D; 

    public TextMeshProUGUI TMP_Resistance;
    public TextMeshProUGUI TMP_Current;
    public TextMeshProUGUI TMP_DCVoltage;
    public TextMeshProUGUI TMP_ACVoltage;

    public void UpdateDisplay(string value, RegulatorController.MultimeterMode mode)
    {
        if (display3D != null) 
            display3D.text = value;

        TMP_Resistance.text = "Ω 0";
        TMP_Current.text = "A 0";
        TMP_DCVoltage.text = "V 0";
        TMP_ACVoltage.text = "V~ 0";

        switch (mode)
        {
            case RegulatorController.MultimeterMode.Off:
                if (display3D != null) display3D.text = "0";
                break;
            case RegulatorController.MultimeterMode.Resistance:
                TMP_Resistance.text = "Ω " + value; 
                break;
            case RegulatorController.MultimeterMode.Current:
                TMP_Current.text = "A " + value; 
                break;
            case RegulatorController.MultimeterMode.DCVoltage:
                TMP_DCVoltage.text = "V " + value;
                break;
            case RegulatorController.MultimeterMode.ACVoltage:
                TMP_ACVoltage.text = "V~ " + value;
                break;
        }
    }
}