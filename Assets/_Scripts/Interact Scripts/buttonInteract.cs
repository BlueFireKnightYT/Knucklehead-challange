
using System.Collections.Generic;
using UnityEngine;

public class buttonInteract : MonoBehaviour, IInteractable
{
    //audio source
    AudioSource source;
    //List of voicelines
    public List<AudioClip> voicelines = new List<AudioClip>();
    int index = 0;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }
    public void Interact()
    {
        bool interacted = false;
        //if all voicelines are done, quit game
        if (index >= voicelines.Count)
        {
            Debug.Log("QUIT");
            Application.Quit();
            return;
        }
        else if(!interacted)
        {
            interacted = true;
            //play voiceline
            source.PlayOneShot(voicelines[index]);
            //move one voiceline down
            index++;
        }
    }
}
