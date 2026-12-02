using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class Parameters: ScriptableObject
{
    public int bpm;
    public int beatPerBar;
    public int bars;

    public InputMode inputMode;
    public bool fKeysOn;

    //Instruments sounds
    [SerializeField] private SoundSets _soundSetsSO;
    public SoundSets SoundSetsSO => _soundSetsSO;
    public string player1SoundsSet;
    public string player2SoundsSet;

    public int _player1SoundSetValue;
    public int _player2SoundSetValue;

    public bool _player1LeftHanded;
    public bool _player2LeftHanded;

    //For Race Mode
    //Enum short medium long?
    public int numberOfNotes;
    public int numberOfPlayers;

    private string _currentRaceDurationPreset;
    
    [SerializeField] private SerializedDictionary<string, int> _raceDurationPresets = new SerializedDictionary<string, int>();

    private void Awake()
    {
        if (string.IsNullOrEmpty(_currentRaceDurationPreset))
        {
            _currentRaceDurationPreset = _raceDurationPresets.Keys.First();
        }
    }

    public void SetPlayerSoundSet(int player, int value)
    {
        //Or find name? So it's less prone to errors?
        //Or populate it with the names?
        if (player == 0)
        {
            player1SoundsSet = value == 0 ? _soundSetsSO.DefaultSoundSet.soundSetName : _soundSetsSO.SoundSetsPool[value-1].soundSetName;
            _player1SoundSetValue = value;
        }
        else
        {
            player2SoundsSet = value == 0 ? _soundSetsSO.DefaultSoundSet.soundSetName : _soundSetsSO.SoundSetsPool[value - 1].soundSetName;
            _player2SoundSetValue = value;
        }
    }

    public void SetPlayerLeftHand(int player, bool value)
    {
        if (player == 0)
        {
            _player1LeftHanded = value;
        }
        else
        {
            _player2LeftHanded = value;
        }
    }

    public void SetRaceDuration(string preset)
    {
        numberOfNotes =  _raceDurationPresets[preset];
    }

    public string GetCurrentRaceDuration()
    {
        if (string.IsNullOrEmpty(_currentRaceDurationPreset)) return _raceDurationPresets.Keys.First();
        else return _currentRaceDurationPreset;
    }
}

public enum InputMode 
{
    gamepad,
    keyboard,
    keytar
}