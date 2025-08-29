using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed;

    private Rigidbody2D myRigidBody;
    private Vector2 movement;
    private Vector2 destination;
    public bool is_moving = false;
    private Animator animator;
    
    [Header("Sprites")]
    public Sprite[] walkSprites = new Sprite[8]; // E, NE, N, NW, W, SW, S, SE
    public Sprite idleSprite;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); // ← AJOUTÉ
        destination = myRigidBody.position;
        spriteRenderer.sprite = idleSprite;
    }

    void SetWalkingSprite(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        string animationName = "Idle"; // ← AJOUTÉ
        
        if (angle >= -22.5f && angle < 22.5f) animationName = "Walk_Right";
        else if (angle >= 22.5f && angle < 67.5f) animationName = "Walk_UpRight";
        else if (angle >= 67.5f && angle < 112.5f) animationName = "Walk_Up";
        else if (angle >= 112.5f && angle < 157.5f) animationName = "Walk_UpLeft";
        else if (angle >= 157.5f || angle < -157.5f) animationName = "Walk_Left";
        else if (angle >= -157.5f && angle < -112.5f) animationName = "Walk_DownLeft";
        else if (angle >= -112.5f && angle < -67.5f) animationName = "Walk_down";
        else animationName = "Walk_DownRight";
        
        animator.Play(animationName);
    }

    void Update()
    {
        //Debug.Log("Time.timeScale = " + Time.timeScale); // ← AJOUTEZ CETTE LIGNE POUR TEST
        if (Time.timeScale == 0f)
            return;
        // Détection souris
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("clic sur Ui , move ignored");
                return;
            }
            StartCoroutine(CheckForQuickClick());
            // Vector2 mousePos = Mouse.current.position.ReadValue();
            // Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            // destination = new Vector2(mouseWorldPos.x, mouseWorldPos.y);
            // is_moving = true;
        }
        
        // Détection tactile
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            Vector3 touchWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(touchPos.x, touchPos.y, 10f));
            destination = new Vector2(touchWorldPos.x, touchWorldPos.y);
            is_moving = true;
        }

        if (is_moving)
        {
            Vector2 moveDirection = destination - myRigidBody.position;            
            
            if (Vector2.Distance(myRigidBody.position, destination) < 10.5f)
            {
                is_moving = false;
                animator.Play("Idle");
            }
            else
            {
                SetWalkingSprite(moveDirection);
            }
        }
    }

    IEnumerator CheckForQuickClick()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        yield return new WaitForSeconds(0.2f);
        if (!Mouse.current.leftButton.isPressed)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            destination = new Vector2(mouseWorldPos.x, mouseWorldPos.y);
            is_moving = true;
        }
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0f) 
        {
            Debug.Log("FixedUpdate stoppé - timeScale = 0"); // ← AJOUTEZ POUR TEST
            return;
        }
        if (is_moving)
        {
            //Debug.Log("Joueur en mouvement");
            Vector2 direction = (destination - myRigidBody.position).normalized;
            Vector2 newPosition = myRigidBody.position + direction * speed * Time.deltaTime;
            myRigidBody.MovePosition(newPosition);
        }
    }
}
 //Monobehaviour sert a communique avec unity pour faire le lien entre
 // le code c# et unity
