using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class EndGame : MonoBehaviour
{
    public List<GameObject> endGameObjects;

    private bool _endGame = false;

    public int currentLevel = 1;

    private void Awake()
    {
        endGameObjects.ForEach(obj => obj.SetActive(false));
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.transform.GetComponent<Player>();
            
        if (player != null && !_endGame)
        {
            ShowEndGame();
        }
    }

    private void ShowEndGame()
    {
        _endGame = true;
        endGameObjects.ForEach(obj => obj.SetActive(true));

        foreach (var i in endGameObjects)
        {
            i.SetActive(true);
            i.transform.DOScale(0, 0.2f).SetEase(Ease.OutBack).From();
            SaveManager.Instance.SaveLastLevel(currentLevel);
        }
    }
}
