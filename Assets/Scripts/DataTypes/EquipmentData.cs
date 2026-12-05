using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "MyData/Items/Equipment")]
public class EquipmentData : ItemData,IUsable
{
    public void Use()
    {
        Player.Instance.GetComponent<Hands>().Toggle(this);
    }
}
