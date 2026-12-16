using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RaceNote : MonoBehaviour
{
    private bool _onScreen;
    public int value;
    
    private Tweener _shakeTween;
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
        if (_shakeTween != null && _shakeTween.IsActive())
        {
            _shakeTween.Kill();
            transform.position = _startPosition;
        }
        else
        {
            _startPosition = transform.position;
        }

        _shakeTween = transform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato)
            .OnComplete(() => transform.position = _startPosition)
            .OnKill(() => _shakeTween = null);
    }

    public void RightNoteVFX()
    {
        if (_shakeTween != null && _shakeTween.IsActive())
        {
            _shakeTween.Kill();
            transform.position = _startPosition;
        }
    }
}
