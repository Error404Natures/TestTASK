using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class RegulatorController : MonoBehaviour
{
    public MultimeterModel model;
    public MultimeterView view;

    public enum MultimeterMode { Off, Resistance, Current, DCVoltage, ACVoltage, };
    public MultimeterMode currentMode = MultimeterMode.Off;

    public Material highlightMaterial;
    private Material originalMaterial;
    private Renderer knobRenderer;

    public TextMeshProUGUI displayText3D;

    public float rotationAnglePerMode = 72f;

    // Start is called before the first frame update
    void Start()
    {
        knobRenderer = GetComponent<Renderer>();
        originalMaterial = knobRenderer.material;

        UpdateView();
    }

    private void OnMouseEnter()
    {
        knobRenderer.material = highlightMaterial;
    }
    private void OnMouseExit()
    {
        knobRenderer.material = originalMaterial;
    }
    private void OnMouseOver()
    { 
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll == 0) return;

        bool scrollUp = scroll > 0;

        if (scrollUp)
        {
            switch (currentMode)
            {
                case MultimeterMode.Off:
                    currentMode = MultimeterMode.DCVoltage;
                    break;
                case MultimeterMode.DCVoltage:
                    currentMode = MultimeterMode.ACVoltage;
                    break;
                case MultimeterMode.ACVoltage:
                    currentMode = MultimeterMode.Current;
                    break;
                case MultimeterMode.Current:
                    currentMode = MultimeterMode.Resistance;
                    break;
                case MultimeterMode.Resistance:
                    currentMode = MultimeterMode.Off;
                    break;
            }
        }
        else
        {
            switch (currentMode)
            {
                case MultimeterMode.Off:
                    currentMode = MultimeterMode.Resistance;
                    break;
                case MultimeterMode.Resistance:
                    currentMode = MultimeterMode.Current;
                    break;
                case MultimeterMode.Current:
                    currentMode = MultimeterMode.ACVoltage;
                    break;
                case MultimeterMode.ACVoltage:
                    currentMode = MultimeterMode.DCVoltage;
                    break;
                case MultimeterMode.DCVoltage:
                    currentMode = MultimeterMode.Off;
                    break;
            }
        }
        float rotationDirection = scrollUp ? 1 : -1;
        transform.Rotate(Vector3.forward, rotationAnglePerMode * rotationDirection);

        Debug.Log($"Current mode: {currentMode}");
        UpdateView();
        
    }
    private void UpdateView()
    {
        string valueString = model.GetFormatted(currentMode);
        view.UpdateDisplay(valueString, currentMode);
    }
}
