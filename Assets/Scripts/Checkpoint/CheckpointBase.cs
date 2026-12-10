using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CheckpointBase : MonoBehaviour
{
    public SFXType sfxType;
    public MeshRenderer meshRenderer;

    public int Key = 01;
    private bool isActive = false;
    private string checkpointKey = "CheckpointKey";

    private void OnTriggerEnter(Collider other)
    {
        if(!isActive && other.CompareTag("Player"))
        {
            CheckCheckpoint();
        }
    }

    private void CheckCheckpoint()
    {
        PlaySFX();
        TurnItOn();
        SaveCheckpoint();
    }

    private void PlaySFX()
    {
        SFXPool.Instance.Play(sfxType);
    }

    [NaughtyAttributes.Button("Check Checkpoint")]
    private void TurnItOn()
    {
        meshRenderer.material.SetColor("_EmissionColor", Color.white);
        
    }

    private void TurnItOff()
    {
        meshRenderer.material.SetColor("_EmissionColor", Color.grey);
    }

    private void SaveCheckpoint()
    {

        CheckpointManager.Instance.SaveCheckpoint(Key);

        isActive = true;
    }
}
