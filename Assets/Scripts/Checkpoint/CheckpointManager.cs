using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Core.Singleton;

public class CheckpointManager : Singleton<CheckpointManager>
{
    public int lastCheckpointKey = 0;

    public List<CheckpointBase> checkpoints;

    public int currentLevel = 1;

    public bool HasCheckpoint()
    {
        return lastCheckpointKey > 0;
    }

    private void LoadCheckpointFromSave()
    {
        lastCheckpointKey = (int)SaveManager.Instance.setup.checkpoint;
    }

    protected override void Awake()
    {
        base.Awake();
        LoadCheckpointFromSave();
    }

    public void SaveCheckpoint(int key)
    {
        if (key > lastCheckpointKey)
        {
            lastCheckpointKey = key;
            SaveManager.Instance.SaveLastLevel(currentLevel);
        }
    }

    public Vector3 GetLastCheckpointPosition()
    {
        var checkpoint = checkpoints.Find(c => c.Key == lastCheckpointKey);
        return checkpoint.transform.position;
    }
}
