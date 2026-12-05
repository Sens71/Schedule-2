using UnityEngine;

// Перекрёсток со светофорами. На красный машины не въезжают в его зону.
public class Crossroad : MonoBehaviour
{
    public Vector2 size = new(13, 13);

    private TrafficLight[] lights;

    public Bounds Area => new Bounds(transform.position, new Vector3(size.x, 10, size.y));

    private void Awake()
    {
        lights = GetComponentsInChildren<TrafficLight>();
    }

    public void Show(Signal northSouth, Signal eastWest)
    {
        foreach (TrafficLight light in lights)
            light.Show(northSouth, eastWest);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(size.x, 0.1f, size.y));
    }
}
