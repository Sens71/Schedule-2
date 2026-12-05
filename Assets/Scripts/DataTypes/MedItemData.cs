using UnityEngine;

[CreateAssetMenu(fileName = "MedItemData", menuName = "MyData/Items/MedItemData")]
public class MedItemData : ItemData, IUsable
{
    public float healAmount = 50;

    public void Use()
    {   
        if(amount <= 0)
            return;
        ChangeAmount(-1);
        Player.Instance.GetComponent<StatsHandler>().ChangeHealth(healAmount);
    }
}
