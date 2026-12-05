using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum Signal
{
    Green, Yellow, Red
}

// Вся логика движения машин: светофоры, маршруты и очереди.
// Машины и светофоры в сцене только показывают то, что решила система.
public class TrafficSystem : MonoBehaviour
{
    [Header("Сцена")]
    [SerializeField] private Transform carsParent;
    [SerializeField] private Transform waypointsParent;
    [SerializeField] private Transform crossroadsParent;

    [Header("Светофоры")]
    public float greenTime = 10f;
    public float yellowTime = 2f;

    [Header("Машины")]
    public float carLength = 5f;            // длина машины
    public float laneWidth = 3f;            // ширина полосы
    public float minGap = 1.5f;             // на каком расстоянии от препятствия стоим
    public float brakeDistance = 10f;       // за сколько метров до препятствия начинаем тормозить
    public float waypointRadius = 3f;       // когда точка маршрута считается пройденной
    public float yellowPassDistance = 4f;   // на жёлтый проезжаем, если до перекрёстка меньше

    private class Car
    {
        public NavMeshAgent agent;
        public RoadWaypoint target;
        public float maxSpeed;
    }

    private readonly List<Car> cars = new();
    private Crossroad[] crossroads;
    private Signal northSouth;
    private Signal eastWest;
    private float timer;

    private void Start()
    {
        crossroads = crossroadsParent.GetComponentsInChildren<Crossroad>();
        RoadWaypoint[] waypoints = waypointsParent.GetComponentsInChildren<RoadWaypoint>();

        foreach (NavMeshAgent agent in carsParent.GetComponentsInChildren<NavMeshAgent>())
        {
            Car car = new Car();
            car.agent = agent;
            car.maxSpeed = agent.speed;
            car.target = FindWaypointAhead(agent.transform, waypoints);
            if (car.target == null)
                continue;
            agent.destination = car.target.transform.position;
            cars.Add(car);
        }
    }

    private void Update()
    {
        UpdateSignals();
        foreach (Car car in cars)
            Drive(car);
    }

    // Светофоры: зелёный север-юг, жёлтый, зелёный запад-восток, жёлтый и снова по кругу
    private void UpdateSignals()
    {
        float half = greenTime + yellowTime;
        timer += Time.deltaTime;
        if (timer >= half * 2)
            timer -= half * 2;

        Signal ns;
        Signal ew;
        if (timer < greenTime)
        {
            ns = Signal.Green;
            ew = Signal.Red;
        }
        else if (timer < half)
        {
            ns = Signal.Yellow;
            ew = Signal.Red;
        }
        else if (timer < half + greenTime)
        {
            ns = Signal.Red;
            ew = Signal.Green;
        }
        else
        {
            ns = Signal.Red;
            ew = Signal.Yellow;
        }

        if (ns == northSouth && ew == eastWest)
            return;

        northSouth = ns;
        eastWest = ew;
        foreach (Crossroad crossroad in crossroads)
            crossroad.Show(northSouth, eastWest);
    }

    private void Drive(Car car)
    {
        if (car.target == null)
            return;

        // 1. Доехали до точки маршрута - едем к следующей
        if (FlatDistance(car.agent.transform.position, car.target.transform.position) < waypointRadius)
        {
            car.target = car.target.GetNextPoint();
            if (car.target == null)
            {
                car.agent.speed = 0;
                return;
            }
            car.agent.destination = car.target.transform.position;
        }

        // 2. Сколько свободной дороги перед бампером
        float free = brakeDistance + minGap;
        free = Mathf.Min(free, DistanceToCarAhead(car));
        free = Mathf.Min(free, DistanceToClosedCrossroad(car));

        // 3. Чем меньше свободной дороги, тем медленнее едем
        car.agent.speed = car.maxSpeed * Mathf.Clamp01((free - minGap) / brakeDistance);
    }

    private float DistanceToCarAhead(Car car)
    {
        Transform body = car.agent.transform;
        float nearest = float.MaxValue;

        foreach (Car other in cars)
        {
            if (other == car)
                continue;

            Vector3 toOther = other.agent.transform.position - body.position;
            toOther.y = 0;
            float ahead = Vector3.Dot(toOther, body.forward);            // насколько впереди
            float side = Mathf.Abs(Vector3.Cross(body.forward, toOther).y); // насколько сбоку
            if (ahead <= 0 || ahead >= nearest || side > laneWidth / 2)
                continue;

            // встречные и поперечные машины не считаем
            if (Vector3.Dot(body.forward, other.agent.transform.forward) < 0.5f)
                continue;

            nearest = ahead;
        }

        return nearest - carLength;
    }

    // Сколько можно проехать до перекрёстка, на который сейчас нельзя въезжать
    private float DistanceToClosedCrossroad(Car car)
    {
        Transform body = car.agent.transform;
        bool goesNorthSouth = Mathf.Abs(body.forward.z) > Mathf.Abs(body.forward.x);
        Signal signal = goesNorthSouth ? northSouth : eastWest;

        float nearest = float.MaxValue;
        foreach (Crossroad crossroad in crossroads)
        {
            Bounds area = crossroad.Area;

            // уже на перекрёстке - проезжаем его до конца
            if (area.Contains(body.position))
                continue;

            if (!area.IntersectRay(new Ray(body.position, body.forward), out float distance))
                continue;

            float fromBumper = distance - carLength / 2;
            if (fromBumper > nearest || fromBumper > brakeDistance + minGap)
                continue;

            if (!CanEnter(area, signal, fromBumper))
                nearest = fromBumper;
        }

        return nearest;
    }

    private bool CanEnter(Bounds area, Signal signal, float fromBumper)
    {
        // на перекрёстке кто-то застрял - не въезжаем, чтобы не заблокировать поперечную дорогу
        if (HasStoppedCar(area))
            return false;

        if (signal == Signal.Green)
            return true;

        // на жёлтый поздно тормозить, если уже у самого перекрёстка
        if (signal == Signal.Yellow)
            return fromBumper < yellowPassDistance;

        return false;
    }

    private bool HasStoppedCar(Bounds area)
    {
        foreach (Car car in cars)
        {
            if (area.Contains(car.agent.transform.position) && car.agent.velocity.magnitude < 1f)
                return true;
        }
        return false;
    }

    // Ближайшая точка маршрута, которая впереди машины
    private RoadWaypoint FindWaypointAhead(Transform body, RoadWaypoint[] waypoints)
    {
        RoadWaypoint best = null;
        float bestDistance = float.MaxValue;

        foreach (RoadWaypoint waypoint in waypoints)
        {
            Vector3 toPoint = waypoint.transform.position - body.position;
            if (Vector3.Dot(toPoint, body.forward) < 0)
                continue;

            float distance = FlatDistance(body.position, waypoint.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = waypoint;
            }
        }

        return best;
    }

    private float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;
        return Vector3.Distance(a, b);
    }
}
