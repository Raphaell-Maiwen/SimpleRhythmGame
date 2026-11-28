using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenuWithBPM : OptionsMenu
{
    [SerializeField] private Slider _bpmSlider;
    [SerializeField] private TextMeshProUGUI _bpmText;
    
    [SerializeField] private Slider _beatPerBarSlider;
    [SerializeField] private TextMeshProUGUI _beatPerBarText;

    [SerializeField] private Slider _barsPerSoloSlider;
    [SerializeField] private TextMeshProUGUI _barsPerSoloText;

    [SerializeField] private int bpm;
    [SerializeField] private int beatPerBar;
    [SerializeField] private int bars;

    protected override void OnEnable()
    {
        _bpmText.text = _parameters.bpm.ToString();
        _bpmSlider.value = _parameters.bpm;
        _bpmSlider.onValueChanged.AddListener(delegate {BPMValueChanged ();});
        
        _beatPerBarText.text = _parameters.beatPerBar.ToString();
        _beatPerBarSlider.value = _parameters.beatPerBar;
        _beatPerBarSlider.onValueChanged.AddListener(delegate {BeatPerBarValueChanged ();});

        _barsPerSoloText.text = _parameters.bars.ToString();
        _barsPerSoloSlider.value = _parameters.bars;
        _barsPerSoloSlider.onValueChanged.AddListener(delegate {BarsPerSoloValueChanged ();});
        
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        _bpmSlider.onValueChanged.RemoveListener(delegate {BPMValueChanged ();});
        _beatPerBarSlider.onValueChanged.RemoveListener(delegate {BeatPerBarValueChanged ();});
        _barsPerSoloSlider.onValueChanged.RemoveListener(delegate { BarsPerSoloValueChanged(); });
        base.OnDisable();
    }
    
    void BPMValueChanged()
    {
        _parameters.bpm = (int)_bpmSlider.value;
        _bpmText.text = _parameters.bpm.ToString();
    }

    void BeatPerBarValueChanged()
    {
        _parameters.beatPerBar = (int)_beatPerBarSlider.value;
        _beatPerBarText.text = _parameters.beatPerBar.ToString();
    }

    void BarsPerSoloValueChanged()
    {
        _parameters.bars = (int)_barsPerSoloSlider.value;
        _barsPerSoloText.text = _parameters.bars.ToString();
    }

    public override void ResetToDefault()
    {
        _parameters.bpm = bpm;
        _parameters.beatPerBar = beatPerBar;
        _parameters.bars = bars;
        
        _bpmSlider.value = _parameters.bpm;
        _beatPerBarSlider.value = _parameters.beatPerBar;
        _barsPerSoloSlider.value = _parameters.bars;
        
        _bpmText.text = _parameters.bpm.ToString();
        _beatPerBarText.text = _parameters.beatPerBar.ToString();
        _barsPerSoloText.text = _parameters.bars.ToString();
        
        base.ResetToDefault();
    }
}



















