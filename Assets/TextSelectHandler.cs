using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TextSelectHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public TextMeshProUGUI theText;
    public Color color;

    private void Start()
    {
        theText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        theText.color = color; //Or however you do your color
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        theText.color = Color.white; //Or however you do your color
    }

    private void OnEnable()
    {
        // Reset the color when the GameObject is enabled
        if (theText != null)
        {
            theText.color = Color.white; // Reset to default color
        }
    }
}