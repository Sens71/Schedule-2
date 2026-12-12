using UnityEngine;
using UnityEngine.InputSystem;

public class SeedTube : MonoBehaviour
{
    public SeedItemData seed;
    public float warpDistance = 3;
    [SerializeField] private Animator animator;
    private PlayerInputActions _inputActions;

    private void Start()
    {
        _inputActions = Player.Instance.inputActions;
    }

    private void Update()
    {
        if (seed.amount <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        if (_inputActions.PlayerControl.Attack.WasPressedThisFrame())
        {
            animator.Play("Sow");
        }
        Ray ray = Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
        if (Physics.Raycast(ray, out RaycastHit hit, warpDistance))
        {
            if (hit.collider.TryGetComponent(out Pot pot))
            {
                pot.Select();
                if (_inputActions.PlayerControl.Attack.WasPressedThisFrame())
                {
                    Plant plant = seed.plants[Random.Range(0, seed.plants.Length)];
                    if (pot.PlantSeed(plant))
                    {
                        seed.ChangeAmount(-1);
                    }
                }
            }
        }
    }
}
