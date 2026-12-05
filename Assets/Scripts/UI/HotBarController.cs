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
    
    private PlayerInputActions input;
    private ItemData[] items = new ItemData[8];

    private void OnEnable()
    {
        input = Player.Instance.inputActions;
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
        int index = slots.IndexOf(target);
        if(index == -1)
            return;
        if(source.userData is not IUsable)
            return;
        SetItem(index,(ItemData)source.userData);
    }

    private void OnGrabbed(VisualElement source)
    {
        if (source.userData is not IUsable)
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

    private void Update()
    {
        if(input.PlayerControl.Hotkey1.WasPressedThisFrame()) Use(0);
        if(input.PlayerControl.Hotkey2.WasPressedThisFrame()) Use(1);
        if(input.PlayerControl.Hotkey3.WasPressedThisFrame()) Use(2);
        if(input.PlayerControl.Hotkey4.WasPressedThisFrame()) Use(3);
        if(input.PlayerControl.Hotkey5.WasPressedThisFrame()) Use(4);
        if(input.PlayerControl.Hotkey6.WasPressedThisFrame()) Use(5);
        if(input.PlayerControl.Hotkey7.WasPressedThisFrame()) Use(6);
        if(input.PlayerControl.Hotkey8.WasPressedThisFrame()) Use(7);
    }

    private void Use(int index)
    {
        if(items[index] is IUsable item)
            item.Use();
    }

    private void SetItem(int index, ItemData item)
    {
        if(items[index] != null)
            items[index].OnChange -= Refresh;
        
        items[index] = item;
        item.OnChange += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null && items[i].amount <= 0)
            {
                items[i].OnChange -= Refresh;
                items[i] = null;
            }
            VisualElement icon = slots[i].Q<VisualElement>("Icon");
            if(items[i] != null)
                icon.style.backgroundImage = new StyleBackground(items[i].icon);
            else
            {
                icon.style.backgroundImage = StyleKeyword.Null;
            }
        }
    }
}
