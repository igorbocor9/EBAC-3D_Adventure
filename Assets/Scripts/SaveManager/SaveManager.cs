using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Core.Singleton;
using System.IO;
using System;

public class SaveManager : Singleton<SaveManager>
{
    [SerializeField] private SaveSetup _saveSetup;
    private string _path = Application.streamingAssetsPath + "/save.txt";

    public int LastLevel;

    public Action<SaveSetup> FileLoaded;

    public SaveSetup setup
    {
        get { return _saveSetup; }
    }

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
    }

    private void CreateNewSave()
    {
        _saveSetup = new SaveSetup();
        _saveSetup.lastLevel = 0;
        _saveSetup.playerName = "igor";
    }

    private void Start()
    {
        Invoke(nameof(Load), 0.1f);
    }

    #region SAVE
    [NaughtyAttributes.Button]
    private void Save()
    {

        string json = JsonUtility.ToJson(_saveSetup);
        Debug.Log(json);
        SaveFile(json);
    }

    public void SaveItems()
    {
        _saveSetup.coins = Items.ItemManager.Instance.GetItemByType(Items.ItemType.COIN).soInt.value;
        _saveSetup.health = Items.ItemManager.Instance.GetItemByType(Items.ItemType.LIFE_PACK).soInt.value;
        Save();
    }

    public void SaveCheckpoint()
    {
        _saveSetup.checkpoint = CheckpointManager.Instance.lastCheckpointKey;
        Save();
    }

    public void SaveLastLevel(int level)
    {
        _saveSetup.lastLevel = level;
        SaveItems();
        SaveCheckpoint();
        Save();
    }
    #endregion

    private void SaveFile(string json)
    {
        File.WriteAllText(_path, json);
    }

    [NaughtyAttributes.Button]
    private void Load()
    {
        string fileLoaded = "";

        if (File.Exists(_path))
        {
            fileLoaded = File.ReadAllText(_path);
            _saveSetup = JsonUtility.FromJson<SaveSetup>(fileLoaded);

            LastLevel = _saveSetup.lastLevel;
        }
        else
        {
            CreateNewSave();
            Save();
        }

        

        FileLoaded?.Invoke(_saveSetup);
    }

    [NaughtyAttributes.Button]
    private void SaveLevelOne()
    {
        SaveLastLevel(1);
    }
}

[System.Serializable]

public class SaveSetup
{
    public int lastLevel;
    public float coins;
    public float health;
    public float checkpoint;

    public string playerName;
}
