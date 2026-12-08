
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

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

    Quaternion rotato;

    // Knockback settings
    private bool isKnockedBack = false;
    public float knockbackDuration = 0.25f;

    void Update()
    {
        if (isKnockedBack)
            return;

        if (Keyboard.current.shiftKey.isPressed)
        {
            Run();
        }
        else
        {
            Movement();
        }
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
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = princeLeft;

            rotato = Quaternion.Euler(0, 0, 0);
            weapons.transform.rotation = rotato;
            weapons.transform.localScale = new Vector3(-1, 1, 1);
            weapons.transform.localPosition = new Vector3(1.55999994f, -0.0199999996f, 0f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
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
            speedY = moveSpeed;
            spriteRenderer.sprite = princeBack;

            rotato = Quaternion.Euler(0f, 0f, 90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-2.9000001f, 3.45000005f, 0f);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = princeFront;

            rotato = Quaternion.Euler(0f, 0f, -90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-0.649999976f, 0.5f, 0f);
        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);
    }

    void Run()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = princeLeft;

            rotato = Quaternion.Euler(0, 0, 0);
            weapons.transform.rotation = rotato;
            weapons.transform.localScale = new Vector3(-1, 1, 1);
            weapons.transform.localPosition = new Vector3(1.55999994f, -0.0199999996f, 0f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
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
            speedY = moveSpeed;
            spriteRenderer.sprite = princeBack;

            rotato = Quaternion.Euler(0f, 0f, 90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-2.9000001f, 3.45000005f, 0f);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = princeFront;

            rotato = Quaternion.Euler(0f, 0f, -90f);
            weapons.transform.localScale = new Vector3(1, 1, 1);
            weapons.transform.rotation = rotato;
            weapons.transform.localPosition = new Vector3(-0.649999976f, 0.5f, 0f);
        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX * 2, speedY * 2);
    }
}
