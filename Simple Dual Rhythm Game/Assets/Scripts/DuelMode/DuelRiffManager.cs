using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuelRiffManager : RiffManager
{
    private DuelMode _duelMode;

    private void Start()
    {
        _riffEventChannel.OnActivateLastRiff += ActivateLastRiff;
        _riffEventChannel.OnRPressed += OnRPressed;
        _riffEventChannel.OnPlayNote += PlayNote;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _riffEventChannel.OnActivateLastRiff -= ActivateLastRiff;
        _riffEventChannel.OnRPressed -= OnRPressed;
        _riffEventChannel.OnPlayNote -= PlayNote;
    }

    public void Init(PlayersManager playersManager, PauseMenu pauseMenu, GameLoop duelMode)
    {
        base.Init(playersManager, pauseMenu);

        if (duelMode != null)
        {
            _duelMode = (DuelMode)duelMode;
        }
    }

    protected new void PlayNoteSound(int noteIndex)
    {
        if (!_isLastRiff)
        {
            AudioManager.Instance.PlayNote(_playersManager.CurrentPlayer.index, noteIndex);
        }
        else
        {
            AudioManager.Instance.PlayFinaleNote(_playersManager.CurrentPlayer.index, noteIndex);
        }
    }

    public override void GameStateChanged()
    {
        base.GameStateChanged();
        Debug.Log("Duel Riff Game State Changed");
        
        if (PhasesManager.CurrentState == GameState.Recording && _riffLength == 0)
        {
            EmptyRiffAlert();
            //TODO: Make metronome static???
            //_duelMode.Metronome.IncreaseMetronomeCounter();
            return;
        }

        PhasesManager.ChangeState(PhasesManager.CurrentStateIndex + 1);
        PhasesManager.ChangeNextState(PhasesManager.NextStateIndex + 1);
        
        //Reset the riff if we're recording again, change player if it's a silence...
        //TODO: How to take the error margin into account?
        if (PhasesManager.CurrentState == GameState.ChangePlayer) {
            _playersManager.ChangeCurrentPlayer();
            PhasesManager.ChangeState(PhasesManager.CurrentStateIndex + 1);
        }
        if (PhasesManager.NextState == GameState.Recording) {
            _riffLength = 0;
        }
        else if(PhasesManager.CurrentState != GameState.Playing)
        {
            _riffEventChannel.UnplayAllNotes();
        }
        
        //A generic "phase changed" event

        if (_duelMode && _duelMode.IsGameEnded) 
        {
            return;
        }

        //Conditional here? Or called from PhasesManager event???
        _riffEventChannel.NextBarRequested();

        //Change this code slightly when supporting multiple bars
        notesSucceeded = 0;
        madeMistake = false;
    }

    public void SetScriptables(RiffEventChannel riffEventChannel, MetronomeEventChannel metronomeEventChannel, Parameters parameters)
    {
        _riffEventChannel = riffEventChannel;
        _metronomeEventChannel = metronomeEventChannel;
        _parameters = parameters;
    }

    public void ActivateLastRiff()
    {
        _isLastRiff = true;
    }
}
