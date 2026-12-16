using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;
using static RaceMode;

public class RacePlayer : MonoBehaviour
{
    private Queue<int> _playerNotesQueue = new Queue<int>();

    private Queue<RaceNote> _spawnedRaceNotes = new Queue<RaceNote>();
    //TODO: Modify this
    private Transform _notesTarget;
    private List<NestedRaceNotesList> _currentPool = new List<NestedRaceNotesList>();
    private RaceMode _raceMode;
    private Text _notesLeftText;

    private int _playerIndex;

    private Coroutine _moveNotesDownCoroutine;
    private float _moveDownSpeed;
    
    private List<Tweener> _tweeners = new List<Tweener>();
    
    private float _punchStrenght = 0.5f;
    private float _punchDuration = 0.5f;
    private int _punchVibrato = 10;
    private Vector3 _originalScale;
    
    private Text _penaltyPopup;
    [SerializeField] private float _popupRiseDistance = 40f;
    [SerializeField] private float _popupDuration = 1.6f;

    private Sequence _popupSequence;

    public void Init(Transform notesSpawnAnchor, List<NestedRaceNotesList> currentPool, RaceMode raceMode, int playerIndex, Text notesLeft, Text penaltyPopup, float moveDownSpeed) 
    {
        _notesTarget = notesSpawnAnchor;
        _currentPool = currentPool;
        _raceMode = raceMode;
        _playerIndex = playerIndex;
        _notesLeftText = notesLeft;
        _penaltyPopup = penaltyPopup;
        _moveDownSpeed = moveDownSpeed;
        
        BuildPenaltyPopup();
    }

    private void BuildPenaltyPopup()
    {
        _popupSequence?.Kill();

        RectTransform rect = _penaltyPopup.rectTransform;
        float baseY = rect.anchoredPosition.y;

        Color c = _penaltyPopup.color;
        c.a = 1f;
        _penaltyPopup.color = c;
        _penaltyPopup.raycastTarget = false;

        _popupSequence = DOTween.Sequence()
            .Append(rect.DOAnchorPosY(baseY + _popupRiseDistance, _popupDuration)
                .SetEase(Ease.OutCubic))
            .Insert(_popupDuration * 0.5f, _penaltyPopup.DOFade(0f, _popupDuration * 0.5f))
            .OnComplete(() => _penaltyPopup.gameObject.SetActive(false))
            .SetAutoKill(false)
            .SetLink(gameObject)
            .Pause();

        _penaltyPopup.gameObject.SetActive(false);
    }

    private void Start()
    {
        UpdateNotesLeftUI();
        DOTween.Init(this);
    }
    
    private void ShowPenaltyPopup(int amount)
    {
        _penaltyPopup.text = $"+{amount} notes";
        _penaltyPopup.gameObject.SetActive(true);
        _popupSequence.Restart();   // rewinds position and alpha, so it appears instantly
    }

    public void SpawnBlock() 
    {
        //Check how many notes left
        for (int i = 0; i < _raceMode.GetBlockSize() && _playerNotesQueue.Count != 0; i++)
        {
            var index = _playerNotesQueue.Dequeue();
            var notesList = _currentPool[index].raceNotes;
            var note = notesList[0];

            note.value = index;

            Vector3 notesPos = _notesTarget.transform.position;
            notesPos.y += i * _raceMode.GetNoteSize();

            note.transform.position = notesPos;
            _spawnedRaceNotes.Enqueue(note);
            notesList.RemoveAt(0);
        }
    }

    public void AddToStackNotes(int newNote) 
    { 
        _playerNotesQueue.Enqueue(newNote);
    }

    public void PlayNote(int noteIndex, int playerIndex)
    {
        var note = _spawnedRaceNotes.Peek();
        
        if (noteIndex == note.value)
        {
            GoodNote(playerIndex);

            if (_spawnedRaceNotes.Count == 0)
            {
                CheckEndOfRaceOrBlock();
            }
            else if (_moveNotesDownCoroutine == null)
            {
                _moveNotesDownCoroutine = StartCoroutine("MoveNotesDown");
            }
        }
        else 
        {
            WrongNote(note);
        }

        UpdateNotesLeftUI();
    }

    private void GoodNote(int playerIndex)
    {
        var note = _spawnedRaceNotes.Dequeue();
        note.RightNoteVFX();
        _raceMode.PlaySound(playerIndex, note.value);
        
        note.transform.position = _raceMode._outOfScreenAnchor.transform.position;
        _currentPool[note.value].raceNotes.Add(note);
    }

    private void CheckEndOfRaceOrBlock()
    {
        if (_playerNotesQueue.Count == 0)
        {
            _raceMode.EndOfRace(_playerIndex);
        }
        else
        {
            SpawnBlock();
        }
    }

    private void UpdateNotesLeftUI()
    {
        _notesLeftText.text =  (_playerNotesQueue.Count + _spawnedRaceNotes.Count).ToString();
    }

    private void WrongNote(RaceNote note)
    {
        _raceMode.PlaySound(-1, -1);
        note.WrongNoteVFX();
        
        Transform notesTextTransform = _notesLeftText.transform;

        if (_tweeners.Count == 0)
        {
            _originalScale = notesTextTransform.localScale;
        }

        ResetScale();
        notesTextTransform.localScale = _originalScale;
        
        _tweeners.Add(notesTextTransform.DOPunchScale(new Vector3(_punchStrenght, _punchStrenght, 0), _punchDuration, _punchVibrato, 0));
        
        int penalty = _raceMode.GetNotePenalty();
        
        for (int i = 0; i < penalty; i++)
        {
            _playerNotesQueue.Enqueue(Random.Range(0,4));
        }
        
        ShowPenaltyPopup(penalty);
    }

    private void ResetScale()
    {
        if (_tweeners.Count > 0)
        {
            foreach (var tweener in _tweeners) 
            {
                tweener.Kill();
            }
            _tweeners.Clear();
        }
    }

    private IEnumerator MoveNotesDown()
    {
        while (_spawnedRaceNotes.Peek().transform.position.y - _notesTarget.position.y > 0.1f)
        {
            MoveNotes();
            yield return null;
        }

        MoveNotes();
        _moveNotesDownCoroutine = null;
        yield return null;
    }

    private void MoveNotes()
    {
        var currentNoteY = _notesTarget.position.y;
        int counter = 0;

        foreach (var note in _spawnedRaceNotes)
        {
            float targetHeight = currentNoteY + counter * _raceMode.GetNoteSize();
            Vector3 target = new Vector3(_notesTarget.position.x, targetHeight, _notesTarget.position.z);

            //normalized?
            Vector3 direction = (target - note.transform.position);

            note.transform.position += (direction.normalized * _moveDownSpeed * Time.deltaTime);

            counter++;
        }
    }
}
