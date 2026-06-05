using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelHelper : MonoBehaviour
{
    [SerializeField] private Button _beginButton;
    [SerializeField] private GameObject _blockCounter;
    [SerializeField] private Player _player;

    private void Start()
    {
        _player.enabled = false;
        _blockCounter.SetActive(false);
        _beginButton.onClick.AddListener(Begin);
    }
    
    private void SetLevelSettings()
    {
        Application.targetFrameRate = 60;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Begin()
    {
        gameObject.SetActive(false);
        _player.enabled = true;
        _blockCounter.SetActive(true);
        SetLevelSettings();
    }
}
