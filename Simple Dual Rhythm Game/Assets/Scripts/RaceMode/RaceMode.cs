using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static PlayersManager;

public class RaceMode : GameLoop
{
    [SerializeField] private Parameters _parameters;
    [SerializeField] private int _notesPenalty;
    [SerializeField] private int _notesPerBlock;
    [SerializeField] private float _noteSize;
    [SerializeField] private float _moveDownSpeed;

    [SerializeField] private List<NestedRaceNotesList> _arrowsPool;
    [SerializeField] private List<NestedRaceNotesList> _FKeysPool;
    private List<NestedRaceNotesList> _currentPool = new List<NestedRaceNotesList>();

    [SerializeField] private Transform _notesSpawnAnchorOnePlayer;
    [SerializeField] private Transform _notesSpawnAnchorTwoPlayers1;
    [SerializeField] private Transform _notesSpawnAnchorTwoPlayers2;
    [SerializeField] public Transform _outOfScreenAnchor;

    [SerializeField] private EndOfGameScreen _endOfGameScreen;
    [SerializeField] private TextMeshProUGUI _winnerText;
    [SerializeField] private Text _onePlayerNotesLeft;
    [SerializeField] private Text _player1NotesLeft;
    [SerializeField] private Text _player2NotesLeft;
    [SerializeField] private Text _player1Penalty;
    [SerializeField] private Text _player2Penalty;

    private List<RacePlayer> _players = new List<RacePlayer>();

    public Queue<int> _notes = new Queue<int>();

    public void Start()
    {
        if (_parameters.inputMode == InputMode.keyboard)
        {
            _currentPool = _arrowsPool;
        }
        else if (_parameters.inputMode == InputMode.keytar)
        {
            _currentPool = _FKeysPool;
        }

        if (_parameters.numberOfPlayers == 1)
        {
            CreatePlayer(_notesSpawnAnchorOnePlayer, 0, _onePlayerNotesLeft, _player1Penalty);
        }
        else 
        {
            CreatePlayer(_notesSpawnAnchorTwoPlayers1, 0, _player1NotesLeft, _player1Penalty);
            CreatePlayer(_notesSpawnAnchorTwoPlayers2, 1, _player2NotesLeft, _player2Penalty);
        }

        for (int i = 0; i < _parameters.numberOfNotes; i++)
        {
            //Stack a different range depending on input mode
            int newNote = Random.Range(0, 4);
            _notes.Enqueue(newNote);

            foreach(RacePlayer player in _players)
            {
                player.AddToStackNotes(newNote);
            }
        }

        foreach (RacePlayer player in _players)
        {
            player.SpawnBlock();
        }
    }

    private void CreatePlayer(Transform anchor, int playerIndex, Text playerNotesLeftText, Text playerPenaltyText) 
    {
        RacePlayer player = gameObject.AddComponent<RacePlayer>();
        player.Init(anchor, _currentPool, this, playerIndex, playerNotesLeftText, playerPenaltyText, _moveDownSpeed);
        _players.Add(player);
    }

    public override void PlayNote(int noteIndex, int playerIndex, int currentPlayerIndex)
    {
        if (playerIndex < _players.Count && enabled)
        {
            _players[playerIndex].PlayNote(noteIndex, playerIndex);
        }
    }

    public override bool GetEntryGatePosition()
    {
        return true;
    }

    public void PlaySound(int player, int noteCode) 
    {
        if (noteCode > -1)
        {
            AudioManager.Instance.PlayNote(player, noteCode);
        }
        else 
        {
            AudioManager.Instance.PlaySound("WrongNote");
        }
    }

    public void EndOfRace(int playerIndex) 
    {
        if (_parameters.numberOfPlayers == 1)
        {
            CheckHighestScores();
            Debug.Log("End of solo game");
        }
        else
        {
            _endOfGameScreen.gameObject.SetActive(true);
            _endOfGameScreen.Init(playerIndex + 1);
        }
        Time.timeScale = 0f;
        this.enabled = false;
    }

    private void CheckHighestScores() 
    { 
        //Compare depending on modes
    }

    public int GetBlockSize() 
    {
        return _notesPerBlock;
    }

    public float GetNoteSize() 
    {
        return _noteSize;
    }

    public int GetNotePenalty()
    {
        return _notesPenalty;
    }

    [System.Serializable]
    public class NestedRaceNotesList
    {
        public List<RaceNote> raceNotes;
    }
}
