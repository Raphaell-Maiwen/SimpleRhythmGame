using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RiffManager : MonoBehaviour
{
    //Access GameLoop here, and DuelMode in DuelRiffManager ish
    
    public bool _isLastRiff;
    
    [SerializeField] protected Parameters _parameters;
    [SerializeField] protected RiffEventChannel _riffEventChannel;
    [SerializeField] protected MetronomeEventChannel _metronomeEventChannel;
    
    protected PlayersManager _playersManager;
    protected PauseMenu _pauseMenu;
    
    protected int _riffLength;
    protected int notesSucceeded;
    protected bool madeMistake = false;
    
    private bool _isPausingForEmptySolo;
    
    private List<NoteIcon> _currentTrackedNotes = new List<NoteIcon>();

    protected virtual void Awake()
    {
        Debug.Log("Riff Manager note added");
    }

    public void Init(PlayersManager playersManager, PauseMenu pauseMenu)
    {
        _playersManager = playersManager;
        _pauseMenu = pauseMenu;
        
        _riffEventChannel.OnNoteEnteredTracker += AddTrackedNote;
        _riffEventChannel.OnNoteExitedTracker += RemoveTrackedIcon;
        _metronomeEventChannel.OnNextPhase += GameStateChanged;
    }

    protected virtual void OnDestroy()
    {
        _metronomeEventChannel.OnNextPhase -= GameStateChanged;
        _riffEventChannel.OnRPressed -= OnRPressed;
        _riffEventChannel.OnNoteEnteredTracker -= AddTrackedNote;
        _riffEventChannel.OnNoteExitedTracker -= RemoveTrackedIcon;
    }

    //Have events for notes succeeded
    public void PlayNote(int noteIndex, int playerIndex, int currentPlayerIndex)
    {
        if (playerIndex != currentPlayerIndex) return;
        
        if (PhasesManager.CurrentState == GameState.Recording) {
            _riffLength++;
            _riffEventChannel.NotePlayed(noteIndex);
            PlayNoteSound(noteIndex);
        }
        else if (PhasesManager.CurrentState == GameState.Playing 
                 || PhasesManager.NextState == GameState.Playing) {
            if (IsRightNote(noteIndex)) {
                notesSucceeded++;
                int points = notesSucceeded * 10;
                _playersManager.MakePoints(points);

                if (PhasesManager.CurrentState == GameState.Silence)
                {
                    Debug.Log("Made points in silence");
                }

                //Bonus points for a perfect solo
                if (notesSucceeded == _riffLength && !madeMistake) {
                    //Should be 200 for composer and 400 for the other, will change at some point
                    _playersManager.MakePoints(400);
                }

                PlayNoteSound(noteIndex);
            }
            else {
                madeMistake = true;

                int penalty = 0;
                switch (_riffLength)
                {
                    case < 4: penalty = 10;
                        break;
                    case < 10: penalty = 20;
                        break;
                    case < 25: penalty = 50;
                        break;
                    default: penalty = 100;
                        break;
                }
                
                _playersManager.MakePoints(-penalty);
                AudioManager.Instance.PlaySound("WrongNote");
            }
        }
    }
    
    bool IsRightNote(int noteIndex)
    {
        NoteIcon closestMatch = null;
        NoteIcon closestAny = null;
        float matchDist = float.MaxValue;
        float anyDist = float.MaxValue;

        foreach (NoteIcon note in _currentTrackedNotes)
        {
            if (note.GetState() != NoteState.Unplayed) continue;

            float dist = _riffEventChannel.SqrDistanceToTracker(note);

            if (closestAny == null || dist < anyDist)
            {
                closestAny = note;
                anyDist = dist;
            }

            if (note.GetIndex() == noteIndex && (closestMatch == null || dist < matchDist))
            {
                closestMatch = note;
                matchDist = dist;
            }
        }

        if (closestMatch != null)
        {
            closestMatch.ChangeState(NoteState.Played);
            _currentTrackedNotes.Remove(closestMatch);
            return true;
        }

        if (closestAny != null)
        {
            closestAny.ChangeState(NoteState.Wrong);
            _currentTrackedNotes.Remove(closestAny);
        }

        return false;
    }
    
    public void AddTrackedNote(NoteIcon noteIcon)
    {
        if (PhasesManager.CurrentState == GameState.Playing || (PhasesManager.CurrentState == GameState.Silence && PhasesManager.NextState == GameState.Playing))
        {
            _currentTrackedNotes.Add(noteIcon);
        }
    }

    public void RemoveTrackedIcon(NoteIcon noteIcon) 
    {
        if (PhasesManager.CurrentState == GameState.Playing)
        {
            if (noteIcon.GetState() == NoteState.Unplayed)
            {
                noteIcon.ChangeState(NoteState.Missed);
            }

            _currentTrackedNotes.Remove(noteIcon);
        }
    }
    
    public virtual void GameStateChanged()
    {
        Debug.Log("Basic Game State Changed");
    }

    //Different implementation for DuelMode

    protected virtual void PlayNoteSound(int noteIndex)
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

    public void OnRPressed(int playerIndex, int currentPlayerIndex) 
    {
        if(_isPausingForEmptySolo && (playerIndex == -1 || playerIndex == currentPlayerIndex))
        {
            Time.timeScale = 1;

            PhasesManager.ChangeState(0);
            PhasesManager.ChangeNextState(1);
            _riffEventChannel.NextBarRequested();
            
            _riffEventChannel.SetForgotRecordUI(false);
            _riffEventChannel.EmptySoloResolved();

            _pauseMenu.TogglePauseMenuBehaviour();
            _isPausingForEmptySolo = false;
        }
    }

    protected void EmptyRiffAlert() 
    {
        _isPausingForEmptySolo = true;
        //Call in duelMode
        _pauseMenu.TogglePauseMenuBehaviour();
        _riffEventChannel.SetForgotRecordUI(true);

        Time.timeScale = 0;
    }
}
