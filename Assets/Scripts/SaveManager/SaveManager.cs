using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class SaveManager : MonoBehaviour
{
    [NaughtyAttributes.Button("Save")]
    private void Save()
    {
        SaveSetup setup = new SaveSetup();
        setup.lastLevel = 2;
        setup.playerName = "igor";

        string json = JsonUtility.ToJson(setup);
        Debug.Log(json);
        SaveFile(json);
    }

    private void SaveFile(string json)
    {
        string path = Application.streamingAssetsPath + "/save.txt";
        System.IO.File.WriteAllText(path, json);
    }
}

[System.Serializable]

public class SaveSetup
{
    public int lastLevel;
    public string playerName;
}
