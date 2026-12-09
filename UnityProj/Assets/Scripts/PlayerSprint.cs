
using TMPro;
using UnityEngine;
using System.Collections;

public class PlayerSprint : MonoBehaviour
{
    public GameObject boostIdle;
    public GameObject boostActive;
    public GameObject boostInactive;

    public TMP_Text countdown;

    public float sprintDuration = 5f;
    public float cooldownDuration = 5f;

    private bool canSprint = true;
    private bool isSprinting = false;

    void Start()
    {
        UpdateIcons();
        countdown.text = "";
    }

    void Update()
    {
        // Press Left Shift to sprint
        if (Input.GetKeyDown(KeyCode.LeftShift) && canSprint)
        {
            StartCoroutine(SprintCoroutine());
        }
    }

    IEnumerator SprintCoroutine()
    {
        // Start sprint
        canSprint = false;
        isSprinting = true;

        UpdateIcons();

        // Sprint lasts 5 seconds
        yield return new WaitForSeconds(sprintDuration);

        // End sprint
        isSprinting = false;

        UpdateIcons();

        // Begin cooldown
        yield return StartCoroutine(CooldownCoroutine());

        // Sprint is ready again
        canSprint = true;

        UpdateIcons();
        countdown.text = "";
    }

    IEnumerator CooldownCoroutine()
    {
        float remainingTime = cooldownDuration;

        while (remainingTime > 0)
        {
            countdown.text = Mathf.CeilToInt(remainingTime).ToString();

            yield return new WaitForSeconds(1f);

            remainingTime--;
        }
    }

    void UpdateIcons()
    {
        boostIdle.SetActive(canSprint && !isSprinting);
        boostActive.SetActive(isSprinting);
        boostInactive.SetActive(!canSprint && !isSprinting);
    }
}
