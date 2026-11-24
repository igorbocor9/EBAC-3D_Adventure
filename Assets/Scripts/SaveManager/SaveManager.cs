using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Core.Singleton;


public class SaveManager : Singleton<SaveManager>
{
    private SaveSetup _saveSetup;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this.gameObject);
        _saveSetup = new SaveSetup();
        _saveSetup.lastLevel = 2;
        _saveSetup.playerName = "igor";
    }

    #region SAVE
    [NaughtyAttributes.Button]
    private void Save()
    {

        string json = JsonUtility.ToJson(_saveSetup);
        Debug.Log(json);
        SaveFile(json);
    }

    public void SaveLastLevel(int level)
    {
        _saveSetup.lastLevel = level;
        Save();
    }
    #endregion

    private void SaveFile(string json)
    {
        string path = Application.streamingAssetsPath + "/save.txt";
        System.IO.File.WriteAllText(path, json);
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
    public string playerName;
}
