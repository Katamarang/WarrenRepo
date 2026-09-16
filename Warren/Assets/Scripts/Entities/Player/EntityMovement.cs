using Unity.VisualScripting;
using UnityEngine;


public class EntityMovement : MonoBehaviour, IVariableValues
{
    [SerializeField] float baseSpeed;
    float finalSpeed;
    Vector2 _direction;
    public Vector2 _facing { get; private set; }
    bool canMove = true;

    Rigidbody2D rb;
    PlayerAnimator animator;
    EntitySpells entitySpell;
    EntityInput entityInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<PlayerAnimator>();
        entitySpell = GetComponent<EntitySpells>();
        entityInput = GetComponent<EntityInput>();
    }

    private void OnEnable()
    {
        entityInput.OnMovePressed += (t) => { _direction = t.ReadValue<Vector2>().normalized; _facing = _direction; };
        entityInput.OnMoveCanceled += () => _direction = Vector2.zero;

        entitySpell.UpdateValues += UpdateValues;
    } 

    private void OnDisable()
    {
        entityInput.OnMovePressed -= (t) => { _direction = t.ReadValue<Vector2>().normalized; _facing = _direction; };
        entityInput.OnMoveCanceled -= () => _direction = Vector2.zero;

        entitySpell.UpdateValues -= UpdateValues;
    }

    private void FixedUpdate()
    {
        if (!canMove) return; 

        rb.linearVelocity = _direction * finalSpeed;
    }

    private void Update()
    {
        if (!canMove) return;

        animator.SetAnimPos(_facing.x, _facing.y);

        if (rb.linearVelocity != Vector2.zero) animator.SetAnimBool("IsRunning", true);
        else animator.SetAnimBool("IsRunning", false);

        transform.localScale = new Vector2(_facing.x >= 0f ? -1 : 1, 1);
    }

    public void LaunchTowardsFacing(float launchPower)
    {
        rb.AddForce(_facing * launchPower, ForceMode2D.Impulse);
    }

    public void StopMovement() { canMove = false; rb.linearVelocity = Vector2.zero; }
    public void StartMovement() { canMove = true; }

    public void UpdateValues()
    {
        AdjustPlayerSpeed();
    }

    private void AdjustPlayerSpeed()
    {
        finalSpeed = baseSpeed;

        foreach (IAdjustPlayerSpeed playerSpeed in entitySpell.GetSpellsOfType<IAdjustPlayerSpeed>())
        {
            finalSpeed += playerSpeed.AdjustPlayerSpeed(finalSpeed);
        }
    }
}
