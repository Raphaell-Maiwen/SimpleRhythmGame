using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RiffEventChannel", menuName = "ScriptableObjects/RiffEventChannel", order = 1)]
public class RiffEventChannel : ScriptableObject
{
    
    public Action<PlayersManager, PartUI, PauseMenu, GameLoop> OnRiffManagerInitiating;
    public Action<int, int, int> OnPlayNote;
    public Action<int, int> OnRPressed;
    public Action OnActivateLastRiff;
    
    //TODO: delete?
    public void InitRiffManager(PlayersManager playersManager, PartUI partUI, PauseMenu pauseMenu, GameLoop gameLoop)
    {
        OnRiffManagerInitiating?.Invoke(playersManager, partUI, pauseMenu, gameLoop);
    }

    public void PlayNote(int noteIndex, int playerIndex, int currentPlayerIndex)
    {
        OnPlayNote?.Invoke(noteIndex, playerIndex, currentPlayerIndex);
    }

    //Double-check that this doesn't interact with regular pause
    public void RPressed(int playerIndex, int currentPlayerIndex)
    {
        OnRPressed?.Invoke(playerIndex, currentPlayerIndex);
    }

    public void ActivateLastRiff()
    {
        OnActivateLastRiff?.Invoke();
    }
}
