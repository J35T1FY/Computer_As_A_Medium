
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

//idk how significant this was, but i didnt completely get rid of it just in case
//using static Unity.VisualScripting.Round<TInput, TOutput>;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;

    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    public Sprite princeFront;
    public Sprite princeBack;
    public Sprite princeRight;
    public Sprite princeLeft;

    public GameObject weapons;
    private SpriteRenderer weaponRenderer;

    Quaternion rotato;

    // Knockback settings
    private bool isKnockedBack = false;
    public float knockbackDuration = 0.25f;

    //for sprinting

    // Sprint settings
    public float sprintDuration = 5f;
    public float cooldownDuration = 5f;
    public float sprintMultiplier = 2f;

    private float sprintTimer = 0f;
    private float cooldownTimer = 0f;

    private bool isSprinting = false;

    public GameObject boostIdle;
    public GameObject boostActive;
    public GameObject boostInactive;

    void Start()
    {
        weaponRenderer = weapons.GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // Activate sprint when Shift is pressed
        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.wasPressedThisFrame &&
            cooldownTimer <= 0f &&
            !isSprinting)
        {
            isSprinting = true;
            sprintTimer = sprintDuration;
        }

        // Sprint timer
        if (isSprinting)
        {
            sprintTimer -= Time.deltaTime;

            if (sprintTimer <= 0f)
            {
                sprintTimer = 0f;
                isSprinting = false;
                cooldownTimer = cooldownDuration;
            }
        }
        // Cooldown timer
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            cooldownTimer = Mathf.Max(0f, cooldownTimer);
        }


        // Update icons
        boostIdle.SetActive(!isSprinting && cooldownTimer <= 0f);
        boostActive.SetActive(isSprinting);
        boostInactive.SetActive(!isSprinting && cooldownTimer > 0f);

        if (isKnockedBack)
            return;

        // Normal movement or sprint movement
        Movement();
    }


    public void Knockback(Vector2 direction, float force)
    {
        if (isKnockedBack)
            return;

        isKnockedBack = true;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);

        StartCoroutine(KnockbackCooldown());
    }

    IEnumerator KnockbackCooldown()
    {
        yield return new WaitForSeconds(knockbackDuration);

        isKnockedBack = false;
    }

    void Movement()
    {
        float currentSpeed = isSprinting
    ? moveSpeed * sprintMultiplier
    : moveSpeed;

        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -currentSpeed;
            spriteRenderer.sprite = princeLeft;

            rotato = Quaternion.Euler(0, 0, 0);
            weapons.transform.rotation = rotato;
            weapons.transform.localScale = new Vector3(-1, 1, 1);
            weapons.transform.localPosition = new Vector3(1.55999994f, -0.0199999996f, 0f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = currentSpeed;
            spriteRenderer.sprite = princeRight;

            rotato = Quaternion.Euler(0, 0, 0);
            weapons.transform.rotation = rotato;
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.localPosition = new Vector3(-0.75f, 0.00999999978f, 0f);
        }
        else
        {
            speedX = 0;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            speedY = currentSpeed;
            spriteRenderer.sprite = princeBack;

            rotato = Quaternion.Euler(0f, 0f, 90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-2.9000001f, -1.45000005f, 0f);

            weaponRenderer.sortingOrder = 1;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -currentSpeed;
            spriteRenderer.sprite = princeFront;

            rotato = Quaternion.Euler(0f, 0f, -90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-0.649999976f, 0.5f, 0f);

            weaponRenderer.sortingOrder = 2;
        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);
    }

    
        
    
}
