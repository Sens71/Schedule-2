using System;
using UnityEngine;

public class Hands : MonoBehaviour
{
    [SerializeField] private HandSlot[] slots;

    public void Toggle(ItemData item)
    {
        foreach (var slot in slots)
        {
            if (item == slot.item && !slot.model.activeSelf)
            {
                slot.model.SetActive(true);
            }
            else
            {
                slot.model.SetActive(false);
            }
        }
    }
}

[Serializable]
public class HandSlot
{
    public ItemData item;
    public GameObject model;
}
