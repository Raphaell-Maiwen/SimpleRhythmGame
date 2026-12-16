using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RaceNote : MonoBehaviour
{
    private bool _onScreen;
    public int value;
    
    private List<Tweener> _tweeners = new List<Tweener>();
    [SerializeField] private float _shakeDuration;
    [SerializeField] private float _shakeStrength;
    [SerializeField] private int _shakeVibrato;
    private Vector3 _startPosition;

    private void Start()
    {
        DOTween.Init(this);
    }
    
    public void WrongNoteVFX()
    {
        if (_tweeners.Count == 0)
        {
            _startPosition = transform.position;
        }

        ResetTweens();
        transform.position = _startPosition;
        
        _tweeners.Add(transform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato));
    }

    public void RightNoteVFX()
    {
        ResetTweens();
    }

    private void ResetTweens()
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
}
