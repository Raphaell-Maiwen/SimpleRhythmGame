using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private PauseChannel _pauseChannel;
    [SerializeField] private GameObject _container;
    bool _isActive = false;
    bool _isPaused = false;

    private void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePauseMenuUI();
        }
    }

    public void ResumeGame()
    {
        TogglePauseMenuUI();
    }

    public void TogglePauseMenuUI()
    {
        if (!_isActive && _isPaused) return;
        _isActive = !_isActive;

        _container.SetActive(_isActive);

        TogglePauseMenuBehaviour();
    }

    public void TogglePauseMenuBehaviour()
    {
        _isPaused = !_isPaused;
        _pauseChannel.IsPaused = _isPaused;
        
        Time.timeScale = _isPaused ? 0 : 1;

        //TODO: Have a centralized audio system
        _pauseChannel.OnPauseToggle(_isPaused);
    }

    public void PlayAgain()
    {
        _pauseChannel.OnStoppingGame();
        WindowsDeviceApiService.ListWindowsRawDeviceApiDevicesToConsole();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        _pauseChannel.OnStoppingGame();
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
