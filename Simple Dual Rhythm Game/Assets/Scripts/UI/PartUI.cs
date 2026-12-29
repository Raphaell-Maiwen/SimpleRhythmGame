using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static Metronome;

public class PartUI : MonoBehaviour
{
    [SerializeField] private MetronomeEventChannel _metronomeEventChannel;
    [SerializeField] RiffEventChannel _riffEventChannel;
    
    [SerializeField] private Camera _camera;
    [SerializeField] private float[] _orthographicSizeArray;
    
    [SerializeField] private PlayersManager _playersManager;
    [SerializeField] private Parameters _parameters;
    public GameObject trackerAnchor;
    public GameObject trackerAnchorEnd;
    [SerializeField] private Transform _notesIconAnchor;
    [SerializeField] private Transform _entryBar;

    [SerializeField] private GameObject _nextStateMessagePanel;
    [SerializeField] private TextMeshProUGUI _nextPlayerText;
    [SerializeField] private TextMeshProUGUI _nextPhaseText;
    [SerializeField] private GameObject _forgotRecordUI;

    [SerializeField] private GameObject[] _countdownNumbers;

    [SerializeField] private Color _player1BarsColor;
    [SerializeField] private Color _player2BarsColor;
    [SerializeField] private Color _player1UIColor;
    public Color Player1UIColor => _player1UIColor;
    [SerializeField] private Color _player2UIColor;
    public Color Player2UIColor => _player2UIColor;

    [SerializeField] private List<Renderer> _barsMaterials;

    public GameObject barPrefab;

    public float barLength = 14f;

    [HideInInspector]
    public GameObject currentTracker;

    public List<GameObject> trackersList;
    Queue<TrackerData> trackers;

    Vector3 Difference;
    float trackerSpeed;

    [SerializeField] private List<NestedNotesList> _arrowNotesPool;
    [SerializeField] private List<NestedNotesList> _FKeysNotesPool;
    private List<NestedNotesList> _currentPool = new List<NestedNotesList>();

    List<NoteIcon> iconsInPlay;

    bool firstTickDone;

    [SerializeField] private bool _isTutorial = true;
    private bool _isSetUp;

    public class TrackerData {
        public GameObject trackerGO;
        public float timer;
        public float percent;
        public Vector3 startingPos;

        public TrackerData(GameObject tgo, float thisTimer, float thisPercent, Vector3 thisStartingPos) {
            trackerGO = tgo;
            timer = thisTimer;
            percent = thisPercent;
            startingPos = thisStartingPos;
        }
    }

    private void Awake() {
        iconsInPlay = new List<NoteIcon>();

        GenerateBars();

        SetupAnchors();
        
        if (!_isTutorial)
        {
            SetUpCamera();
        }

        if (_parameters.numberOfPlayers > 1)
        {
            if (_playersManager)
            {
                _playersManager.OnCurrentPlayerChanged.AddListener(ChangeBarsColor);
            }
            else
            {
                Debug.LogError("Players manager is not set");
            }
        }

        _metronomeEventChannel.OnFirstTick += FirstTick;
        _metronomeEventChannel.OnStartTutorial += SetUp;
        _metronomeEventChannel.OnTick += UpdateCountdown;
        
        _riffEventChannel.OnNotePlayed += DrawNewNote;
        _riffEventChannel.OnNextBarRequested += SetNextBar;
        _riffEventChannel.OnUnplayAllNotes += UnPlayedAllNotes;
        _riffEventChannel.OnForgotRecordUIChanged += SetForgotRecordUI;
        _riffEventChannel.OnEmptySoloResolved += OnEmptySoloResolved;
        _riffEventChannel.GetSqrDistanceToTracker = SqrDistanceToTracker;
    }

    private void Start()
    {
        SetUp(_parameters.bpm, _parameters.beatPerBar);
    }

    private void OnDestroy()
    {
        if (_playersManager)
        {
            _playersManager.OnCurrentPlayerChanged.RemoveListener(ChangeBarsColor);
        }

        _metronomeEventChannel.OnFirstTick -= FirstTick;
        _metronomeEventChannel.OnNewBar -= NewBar;
        _metronomeEventChannel.OnStartTutorial -= SetUp;
        PhasesManager.OnAllPhasesCycledThrough -= EraseAllNotes;
        
        _riffEventChannel.OnNotePlayed -= DrawNewNote;
        _riffEventChannel.OnNextBarRequested -= SetNextBar;
        _riffEventChannel.OnUnplayAllNotes -= UnPlayedAllNotes;
        _riffEventChannel.OnForgotRecordUIChanged -= SetForgotRecordUI;
        _riffEventChannel.OnEmptySoloResolved -= OnEmptySoloResolved;
        _riffEventChannel.GetSqrDistanceToTracker = null;
    }

    public void SetUp(float bpm, float beatPerBar)
    {
        if (_isSetUp) return;
        _isSetUp = true;
        trackerSpeed = 60 / bpm * beatPerBar * (2 + _parameters.bars);

        //Assign icons according to controller / keyboard style
        if (_parameters.inputMode == InputMode.keyboard)
        {
            _currentPool = _arrowNotesPool;
        }
        else if (_parameters.inputMode == InputMode.keytar)
        {
            _currentPool = _FKeysNotesPool;
        }

        trackers = new Queue<TrackerData>();
        for (int i = trackersList.Count - 1; i > -1; i--) {
            GameObject newTracker = trackersList[i];    
            trackers.Enqueue(new TrackerData(newTracker, 0, 0, newTracker.transform.position));

            var tracker = newTracker.GetComponent<Tracker>();
            
            tracker.OnNoteTriggerEnter.AddListener(_riffEventChannel.NoteEnteredTracker);
            tracker.OnNoteTriggerExit.AddListener(_riffEventChannel.NoteExitedTracker);
        }
        
        _metronomeEventChannel.OnNewBar += NewBar;
        PhasesManager.OnAllPhasesCycledThrough += EraseAllNotes;
    }

    public void ChangeNextStateMessage(GameState nextState, bool playAgain)
    {
        if (_isTutorial) return;
        
        //Put a function / some sort of variable for different scenes (in a scriptable???)
        if (nextState == GameState.Recording)
        {
            _nextStateMessagePanel.SetActive(true);
            _nextPlayerText.text = "Player " + (_playersManager.CurrentPlayer.index + 1);
            _nextPlayerText.color = _playersManager.CurrentPlayer.index == 0 ? _player1UIColor : _player2UIColor;
            _nextPhaseText.text = ": Prepare to record";
        }
        else if (nextState == GameState.Playing)
        {
            _nextStateMessagePanel.SetActive(true);
            _nextPlayerText.text = "Player " + (_playersManager.CurrentPlayer.index + 1);
            _nextPlayerText.color = _playersManager.CurrentPlayer.index == 0 ? _player1UIColor : _player2UIColor;
            _nextPhaseText.text = ": Prepare to play" + (playAgain ? " AGAIN!" : "");
        }
        else if (nextState == GameState.Silence)
        {
            _nextStateMessagePanel.SetActive(false);
        }
    }

    public void SetForgotRecordUI(bool isActive)
    {
        _forgotRecordUI.SetActive(isActive);
    }

    void ChangeBarsColor()
    {
        foreach (var bar in _barsMaterials)
        {
            bar.material.color = _playersManager.CurrentPlayer.index == 0 ? _player1BarsColor : _player2BarsColor;
        }
    }

    public void ChangeTempo(float bpm, float beatPerBar) {
        trackerSpeed = 60 / bpm * beatPerBar * (2 + _parameters.bars);
        foreach (TrackerData b in trackers) {
            b.timer /= 1.2f;
        }
    }

    public void NewBar()
    {
        bool playAgain = PhasesManager.GetPreviousState(PhasesManager.CurrentStateIndex) == GameState.ChangePlayer;
            
        ClearCountdown();
        ChangeNextStateMessage(PhasesManager.NextState, playAgain);
    }

    public void SetNextBar()
    {
        TrackerData newTrackerData = trackers.Dequeue();

        if (PhasesManager.NextState != GameState.Silence)
        {
            newTrackerData.startingPos = trackerAnchor.transform.position;
            newTrackerData.trackerGO.transform.position = newTrackerData.startingPos;
            newTrackerData.timer = 0;
            newTrackerData.percent = 0;
        }

        newTrackerData.trackerGO.GetComponent<Tracker>().AssignState(PhasesManager.NextState, _isTutorial || _playersManager.CurrentPlayer.index == 0 );
        
        trackers.Enqueue(newTrackerData);
        
        bool playAgain = PhasesManager.GetPreviousState(PhasesManager.CurrentStateIndex) != GameState.ChangePlayer && PhasesManager.NextState == GameState.Playing;
        ChangeNextStateMessage(PhasesManager.NextState, playAgain);
    }
    
    private float SqrDistanceToTracker(NoteIcon note)
    {
        if (currentTracker == null) return float.MaxValue;
        return Vector3.SqrMagnitude(note.transform.position - currentTracker.transform.position);
    }

    public void FirstTick()
    {
        firstTickDone = true;
    }

    public void UpdateCountdown(int metronomeCounter)
    {
        if (PhasesManager.CurrentState != GameState.Silence) return;
        
        _countdownNumbers[metronomeCounter].SetActive(true);

        if (metronomeCounter > 0)
        {
            _countdownNumbers[metronomeCounter - 1].SetActive(false);
        }
    }

    public void ClearCountdown()
    {
        _countdownNumbers[_countdownNumbers.Length -1].SetActive(false);
    }

    private void Update() {
        if (firstTickDone)
        {
            foreach (TrackerData tracker in trackers) {
                tracker.timer += Time.deltaTime;
                tracker.percent = tracker.timer / trackerSpeed;

                tracker.trackerGO.transform.position = tracker.startingPos + Difference * tracker.percent;
            }
        }
    }

    public void DrawNewNote(int i) {
        var noteIconsList = _currentPool[i].noteIcons;

        Vector3 notePos = noteIconsList[0].transform.position;
        notePos.x = currentTracker.transform.position.x;

        var note = noteIconsList[noteIconsList.Count - 1];
        iconsInPlay.Add(note);
        noteIconsList.RemoveAt(noteIconsList.Count - 1);

        note.transform.position = notePos;
        note.Init(i, notePos);
    }

    public void EraseAllNotes() {
        foreach (NoteIcon icon in iconsInPlay) {
            _currentPool[icon.GetIndex()].noteIcons.Add(icon);

            Vector2 notePos = icon.transform.position;
            notePos.x = _notesIconAnchor.transform.position.x;
            icon.transform.position = notePos;

            icon.ChangeState(NoteState.Pooled);
        }

        iconsInPlay.Clear();
        currentTracker = null;
    }

    public void UnPlayedAllNotes() {
        for (int i = 0; i < iconsInPlay.Count; i++) {
            iconsInPlay[i].ChangeState(NoteState.Unplayed);
        }
    }
    
    private void OnEmptySoloResolved()
    {
        UpdateCountdown(0);
        SetNextBar();
        currentTracker = null;
    }

    void GenerateBars() {
        for (int i = 1; i < _parameters.bars; i++) {
            Vector3 newBarPos = Vector3.zero;
            newBarPos.x += barLength * (i);
            var newBar = Instantiate(barPrefab, newBarPos, Quaternion.identity);

            foreach (var line in newBar.GetComponentsInChildren<Renderer>())
            {
                _barsMaterials.Add(line);
            }
        }
    }

    private void SetupAnchors() {
        Vector3 entryBarPos = _entryBar.position;
        Vector3 exitBarPos = entryBarPos;
        exitBarPos.x += barLength * _parameters.bars + barLength;

        Vector3 trackerAnchorPos = entryBarPos;
        trackerAnchorPos.x -= barLength;
        trackerAnchorPos.z = trackerAnchor.transform.position.z;
        trackerAnchor.transform.position = trackerAnchorPos;

        Vector3 trackerAnchorEndPos = exitBarPos;
        trackerAnchorEndPos.z = trackerAnchor.transform.position.z;
        trackerAnchorEnd.transform.position = trackerAnchorEndPos;

        Difference = trackerAnchorEnd.transform.position - trackerAnchor.transform.position;
    }

    private void SetUpCamera()
    {
        if (_parameters.bars > 1)
        {
            Vector3 cameraPos = _camera.transform.position;
        
            cameraPos.x = barLength / 2 * (_parameters.bars - 1);
            _camera.transform.position = cameraPos;
        
            _camera.orthographicSize = _orthographicSizeArray[_parameters.bars - 1];
        }
    }

    [System.Serializable]
    public class NestedNotesList {
        public List<NoteIcon> noteIcons;
    }
}