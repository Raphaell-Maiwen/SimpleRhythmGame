using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MetronomeEventChannel : ScriptableObject
{
    private Metronome _metronome;
    public Metronome Metronome => _metronome;

    public Action OnFirstTick;
    public Action<int> OnTick;
    public Action OnNextPhase;
    public Action OnNewBar;
    public Action<int,int> OnTempoChanged;

    public Action<float, float, UnityAction<NoteIcon>, UnityAction<NoteIcon>> OnStartTutorial;
    
    public void RegisterMetronome(Metronome metronome)
    {
        _metronome = metronome;
    }

    public void StartTutorial(TutorialStepsManager stepsManager, Action firstTick)
    {
        _metronome.TutorialStartGame(stepsManager, firstTick);
        
        //OnStartTutorial?.Invoke(60, 4, _riffManager.AddTrackedNote, _riffManager.RemoveTrackedIcon);
    }

    public void FirstTick()
    {
        OnFirstTick?.Invoke();
    }

    public void Tick(int tickCounter)
    {
        OnTick?.Invoke(tickCounter);
    }

    public void NewBar()
    {
        PhasesManager.ChangeState(PhasesManager.CurrentStateIndex + 1);
        PhasesManager.ChangeNextState(PhasesManager.NextStateIndex + 1);
        
        OnNewBar?.Invoke();
    }
}