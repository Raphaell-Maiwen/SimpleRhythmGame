using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuelTutorialStep03 : TutorialStep
{
    [SerializeField] private MetronomeEventChannel _metronomeEventChannel;
    [SerializeField] private List<GameState> statesSeries = new List<GameState>();
    
    private bool _playedANote;

    public override void Start()
    {
        base.Start();
        _metronomeEventChannel.StartTutorial(_stepsManager, FirstTick);
        
        PhasesManager.Init(statesSeries, _metronomeEventChannel.Metronome);
        //An event to call setup from partUI???
        
    }

    private void OnDisable()
    {
        //
    }

    private void FirstTick()
    {
        AudioManager.Instance.PlayBeat();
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
