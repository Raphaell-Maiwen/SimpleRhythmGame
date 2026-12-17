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
    
    public Action<int> OnNotePlayed;
    public Action OnNextBarRequested;
    public Action OnUnplayAllNotes;
    public Action<bool> OnForgotRecordUIChanged;
    public Action OnEmptySoloResolved;
    
    public Action<NoteIcon> OnNoteEnteredTracker;
    public Action<NoteIcon> OnNoteExitedTracker;

    public void NotePlayed(int i) => OnNotePlayed?.Invoke(i);
    public void NextBarRequested() => OnNextBarRequested?.Invoke();
    public void UnplayAllNotes() => OnUnplayAllNotes?.Invoke();
    public void SetForgotRecordUI(bool active) => OnForgotRecordUIChanged?.Invoke(active);
    public void EmptySoloResolved() => OnEmptySoloResolved?.Invoke();
    public void NoteEnteredTracker(NoteIcon n) => OnNoteEnteredTracker?.Invoke(n);
    public void NoteExitedTracker(NoteIcon n) => OnNoteExitedTracker?.Invoke(n);
    
    public Func<NoteIcon, float> GetSqrDistanceToTracker;

    public float SqrDistanceToTracker(NoteIcon note)
    {
        return GetSqrDistanceToTracker != null ? GetSqrDistanceToTracker(note) : float.MaxValue;
    }
    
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
