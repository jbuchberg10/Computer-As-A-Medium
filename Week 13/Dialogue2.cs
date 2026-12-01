using TMPro;
using UnityEngine;
using System.Collections;

public class Dialogue3 : MonoBehaviour
{
    public TextMeshProUGUI dialogueText3;

    public string[] dialogues3 =
    {
        "Man, Fruitger Aero is seriously so awesome, isn't it?"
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
            StartCoroutine(ShowDialogue3());
        }
    }
    IEnumerator ShowDialogue3()
    {
        for (int i = 0; i < dialogues3.Length; i++)
        {
            dialogueText3.text = dialogues3[i];
            dialogueText3.text = dialogues3[1];
            dialogueText3.text = "Man, Fruitger Aero is seriously so awesome, isn't it?";

            yield return new WaitForSeconds(3f);
        }

        dialogueText3.text = "";
    }
}
