using TMPro;
using UnityEngine;
using System.Collections;

public class Dialogue2 : MonoBehaviour
{
    public TextMeshProUGUI dialogueText2;

    public string[] dialogues2 =
    {
        "Don't forget to breathe air!"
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
            StartCoroutine(ShowDialogue2());
        }
    }
    IEnumerator ShowDialogue2()
    {
        for (int i = 0; i < dialogues2.Length; i++)
        {
            dialogueText2.text = dialogues2[i];
            dialogueText2.text = dialogues2[1];
            dialogueText2.text = "Don't forget to breathe air!";

            yield return new WaitForSeconds(3f);
        }

        dialogueText2.text = "";
    }
}
