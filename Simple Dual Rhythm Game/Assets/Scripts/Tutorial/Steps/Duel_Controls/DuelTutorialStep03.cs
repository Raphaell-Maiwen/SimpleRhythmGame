using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuelTutorialStep03 : TutorialStep
{
    [SerializeField] private MetronomeEventChannel _metronomeEventChannel;
    [SerializeField] private RiffEventChannel _riffEventChannel;
    [SerializeField] private List<GameState> statesSeries = new List<GameState>();
    
    private bool _playedANote;

    public override void Start()
    {
        base.Start();
        _metronomeEventChannel.StartTutorial(_stepsManager, FirstTick);
        
        //I can ignore the SetUpPhsaesManaager (dealt with)
        //I can ignore the SetUpMetronom (dealt with)
        //Have to do the riffManager stuff
        
        PhasesManager.Init(statesSeries, _metronomeEventChannel.Metronome);
        PhasesManager.OnAllPhasesCycledThrough += OnBarFinished;
        
        DuelRiffManager riffManager = _stepsManager.gameObject.AddComponent<DuelRiffManager>();
        riffManager.SetScriptables(_riffEventChannel, _metronomeEventChannel, _stepsManager.Parameters);
        riffManager.Init(null, _stepsManager.PauseMenu, null);
    }

    private void OnDisable()
    {
        //
        PhasesManager.OnAllPhasesCycledThrough -= OnBarFinished;
    }

    private void FirstTick()
    {
        AudioManager.Instance.PlayBeat();
    }

    private void OnBarFinished()
    {
        ProcessEvent(EventType.BarFinished);
    }

    public override void ProcessEvent(EventType eventType, int code = -1)
    {
        if (eventType == EventType.NotePlayed && PhasesManager.CurrentState == GameState.Playing)
        {
            _playedANote = true;
        }
        else if (eventType == EventType.BarFinished)
        {
            if (_playedANote)
            {
                OnCompleted();
            }
            else
            {
                Debug.Log("You did not play a note");
                //Do the whole press R thingy.
            }
        }
    }
}
