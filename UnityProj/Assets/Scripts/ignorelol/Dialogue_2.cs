using TMPro;
using UnityEngine;
using System.Collections;

public class Dialogue_2 : MonoBehaviour
{
    //public TextMeshProUGUI dialogueText;

    public GameObject npc1;
    public Collider2D npc1Collider;
    public TextMeshProUGUI dialog1;

    public GameObject npc2;
    public Collider2D npc2Collider;
    public TextMeshProUGUI dialog2;

    public GameObject npc3;
    public Collider2D npc3Collider;
    public TextMeshProUGUI dialog3;



    public string[] lostDialogue =
    {
        "Prince!",
        "What are you doing out here?",
        "Did your little brother get lost again?",
        "Well, be sure to get the health packs, if you get hurt!"
    };

    public string[] spikesDialogue =
    {
        "I witnessed some random run",
        "into those random spikes!",
        "Repeatedly, for God's sake!",
        "Surely, you won't do the same, right?"
    };

    public string[] dawnDialogue =
    {
        "Prince, be sure you get",
        "back before dawn!",
        "I don't know who you're",
        "visiting, but I cannot",
        "keep covering for you!"
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowDialogue1());
        }

    }

    IEnumerator ShowDialogue1()
    {
        for (int i = 0; i < lostDialogue.Length; i++)
        {
            yield return new WaitForSeconds(3f);
        }

        dialog1.text = "";
    }

    IEnumerator ShowDialogue2()
    {
        for (int i = 0; i < spikesDialogue.Length; i++)
        {
            yield return new WaitForSeconds(3f);
        }

        dialog2.text = "";
    }

    IEnumerator ShowDialogue3()
    {
        for (int i = 0; i < dawnDialogue.Length; i++)
        {
            yield return new WaitForSeconds(3f);
        }

        dialog3.text = "";
    }
}
