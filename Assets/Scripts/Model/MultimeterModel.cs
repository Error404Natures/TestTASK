using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultimeterModel : MonoBehaviour
{
    public float Resistance = 1000f;
    public float Power = 400f;

    public float CalculateCurrent()
    {
        return Mathf.Sqrt(Power / Resistance);
    }

    public float CalculateDCVoltage()
    {
        return Mathf.Sqrt(Power * Resistance);
    }

    public string GetFormatted(RegulatorController.MultimeterMode mode)
    {
        float value = 0f;
        switch (mode)
        {
            case RegulatorController.MultimeterMode.Off:
                value = 0f;
                break;
            case RegulatorController.MultimeterMode.Resistance:
                value = Resistance;
                break;
            case RegulatorController.MultimeterMode.Current:
                value = CalculateCurrent();
                break;
            case RegulatorController.MultimeterMode.DCVoltage:
                value = CalculateDCVoltage();
                break;
            case RegulatorController.MultimeterMode.ACVoltage:
                value = 0.01f;
                break;
        }
        return value.ToString("F2");
    }
}