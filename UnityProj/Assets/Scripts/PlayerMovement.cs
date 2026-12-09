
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

    Quaternion rotato;

    // Knockback settings
    private bool isKnockedBack = false;
    public float knockbackDuration = 0.25f;

    //for sprinting

    public float cooldown = 0f;
    public float runTimer = 10f;

    public GameObject boostIdle;
    public GameObject boostActive;
    public GameObject boostInactive;

    void Update()
    {
        bool running = Keyboard.current.shiftKey.isPressed;

        if (isKnockedBack)
            return;

        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
            //inactive icon is active
        }
        else if (cooldown <= 0 && runTimer <= 0)
        {
            runTimer = 10f;
            boostIdle.SetActive(true);
            boostInactive.SetActive(false);
        }

        if (running)
        {
            Run();
            runTimer -= Time.deltaTime;
            boostInactive.SetActive(false);
            boostIdle.SetActive(false);
            boostActive.SetActive(true);

            if (runTimer <= 0)
            {
                cooldown = 8f;
                boostInactive.SetActive(true);
                boostActive.SetActive(false);
                running = false;
            }


        }
        else
        {
            Movement();

            if (runTimer > 0f)
            {
                boostIdle.SetActive(true);
                //i dont think this the block below works :(
            }
            else if (runTimer <= 0f && cooldown > 0)
            {
                boostIdle.SetActive(false);
                boostInactive.SetActive(true);
            }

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

    public void Run()
    {

        // all movement will have their individual sprites!

        if (cooldown <= 0f)
        {
            // Horizontal Movement 
            if (Keyboard.current.aKey.isPressed)
            {
                speedX = -moveSpeed; // left + left-facing sprite

                //player character
                spriteRenderer.sprite = princeLeft;

                //weapon
                rotato = Quaternion.Euler(0, 0, 0);

                weapons.transform.rotation = rotato;
                weapons.transform.localScale = new Vector3(-1, 1, 1);
                weapons.transform.localPosition = new Vector3(1.55999994f, -0.0199999996f, 0f);

            }
            else if (Keyboard.current.dKey.isPressed)
            {
                speedX = moveSpeed; // right + right-facing sprite

                //player character
                spriteRenderer.sprite = princeRight;

                //weapon
                rotato = Quaternion.Euler(0, 0, 0);

                weapons.transform.rotation = rotato;
                weapons.transform.localScale = new Vector3(1, 1, 1);
                weapons.transform.localPosition = new Vector3(-0.75f, 0.00999999978f, 0f);

            }
            else
            {
                speedX = 0;
            }

            // Vertical Movement
            if (Keyboard.current.wKey.isPressed)
            {
                speedY = moveSpeed; // up + back sprite

                //player character 
                spriteRenderer.sprite = princeBack;

                //weapon
                rotato = Quaternion.Euler(0f, 0f, 90f); //because transforming the rotation doesn't work the same as scale/position

                weapons.transform.localScale = new Vector3(1, 1, 1);
                weapons.transform.rotation = rotato;
                weapons.transform.localPosition = new Vector3(-2.9000001f, 3.45000005f, 0f);


            }
            else if (Keyboard.current.sKey.isPressed)
            {
                speedY = -moveSpeed; // down + front sprite

                //player character
                spriteRenderer.sprite = princeFront;

                //weapon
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
}
