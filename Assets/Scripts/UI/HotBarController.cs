using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class HotBarController : MonoBehaviour
{
    private Color defaultBorderColor = Color.azure;
    private Color highlightColor = Color.yellow;
    private VisualElement doc;
    private List<VisualElement> slots = new();

    private void OnEnable()
    {
        doc = GetComponent<UIDocument>().rootVisualElement;
        
        slots.Clear();
        slots.Add(doc.Q<VisualElement>("Slot1"));
        slots.Add(doc.Q<VisualElement>("Slot2"));
        slots.Add(doc.Q<VisualElement>("Slot3"));
        slots.Add(doc.Q<VisualElement>("Slot4"));
        slots.Add(doc.Q<VisualElement>("Slot5"));
        slots.Add(doc.Q<VisualElement>("Slot6"));
        slots.Add(doc.Q<VisualElement>("Slot7"));
        slots.Add(doc.Q<VisualElement>("Slot8"));
        Drag.Released += OnReleased;
        Drag.Grabbed += OnGrabbed;
    }

    private void OnDisable()
    {
        Drag.Released -= OnReleased;
        Drag.Grabbed -= OnGrabbed;
    }

    private void OnDown(PointerDownEvent evt)
    {
        
    }

    private void OnReleased(VisualElement source, Vector2 position)
    {
        foreach (VisualElement slot in slots)
        {
            slot.style.borderBottomColor = defaultBorderColor;
            slot.style.borderTopColor = defaultBorderColor;
            slot.style.borderLeftColor = defaultBorderColor;
            slot.style.borderRightColor = defaultBorderColor;
        }
        VisualElement target = source.panel.Pick(position);
        if (!slots.Contains(target))
            return;
        if(source.userData is not ItemData item)
            return;
        VisualElement icon = target.Q<VisualElement>("Icon");
        icon.style.backgroundImage = new StyleBackground(item.icon);
    }

    private void OnGrabbed(VisualElement source)
    {
        if (source.userData is not ItemData item)
        {
            foreach (VisualElement target in slots)
            {
                target.style.borderBottomColor = defaultBorderColor;
                target.style.borderTopColor = defaultBorderColor;
                target.style.borderLeftColor = defaultBorderColor;
                target.style.borderRightColor = defaultBorderColor;
            }
        }
        else
        {
            foreach (VisualElement target in slots)
            {
                target.style.borderBottomColor = highlightColor;
                target.style.borderTopColor = highlightColor;
                target.style.borderLeftColor = highlightColor;
                target.style.borderRightColor = highlightColor;
            }
        }
        
    }
    
}
