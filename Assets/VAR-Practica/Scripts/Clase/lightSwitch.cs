using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class lightSwitch : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> light = new List<GameObject>();
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] Canvas interCanvas;
    [SerializeField] Enemy enemy;

    [Header("AudiosFX")]
    [SerializeField] AudioSource playerAudio;
    [SerializeField] AudioClip fxAudioClip;

    private void Start()
    {
     
    }
    private void OnEnable()
    {
       lightSwitchAction.Enable(); 
    }

    private void OnDisable()
    {
        lightSwitchAction.Disable();
    }


    private void OnTriggerEnter(Collider other)
    {
       interCanvas.gameObject.SetActive(true);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && lightSwitchAction.WasPressedThisFrame())
        {
            if (fxAudioClip != null) { 
                playerAudio.clip = fxAudioClip;
                playerAudio.Play();
                enemy.Level++;
            } 
            foreach (GameObject l in light) { 
                l.SetActive(false);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        foreach (GameObject l in light)
        {
            l.SetActive(true);
        }
        interCanvas.gameObject.SetActive(false);

    }

    void Update()
    {
        
    }
}
