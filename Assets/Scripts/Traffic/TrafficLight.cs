using UnityEngine;

// Светофор только показывает сигнал, решает TrafficSystem.
// У головы модели три стороны с лампами: передняя смотрит туда же, куда синяя ось светофора,
// и показывает сигнал своей дороги, боковые - сигнал поперечной дороги.
public class TrafficLight : MonoBehaviour
{
    [SerializeField] private MeshRenderer head;
    [SerializeField] private Material red;
    [SerializeField] private Material yellow;
    [SerializeField] private Material green;
    [SerializeField] private Material off;

    // Номера материалов ламп в модели: красный, жёлтый, зелёный
    private readonly int[] frontLamps = { 5, 4, 6 };
    private readonly int[] leftLamps = { 2, 1, 3 };
    private readonly int[] rightLamps = { 8, 7, 9 };

    public void Show(Signal northSouth, Signal eastWest)
    {
        bool facesNorthSouth = Mathf.Abs(transform.forward.z) > Mathf.Abs(transform.forward.x);
        Signal own = facesNorthSouth ? northSouth : eastWest;
        Signal cross = facesNorthSouth ? eastWest : northSouth;

        Material[] materials = head.sharedMaterials;
        SetLamps(materials, frontLamps, own);
        SetLamps(materials, leftLamps, cross);
        SetLamps(materials, rightLamps, cross);
        head.sharedMaterials = materials;
    }

    private void SetLamps(Material[] materials, int[] lamps, Signal signal)
    {
        materials[lamps[0]] = signal == Signal.Red ? red : off;
        materials[lamps[1]] = signal == Signal.Yellow ? yellow : off;
        materials[lamps[2]] = signal == Signal.Green ? green : off;
    }
}
