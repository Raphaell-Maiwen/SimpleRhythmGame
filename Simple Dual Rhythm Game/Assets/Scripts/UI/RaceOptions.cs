using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RaceOptions : OptionsMenu
{
    [SerializeField] private TMP_Dropdown _raceDurationDropdown;
    //Maybe first option is number of players?
    //Number of players

    override protected void OnEnable()
    {
        base.OnEnable();
        _raceDurationDropdown.onValueChanged.AddListener(delegate {RaceDurationValueChanged() ;});
    }

    override protected void OnDisable()
    {
        base.OnDisable();
        _raceDurationDropdown.onValueChanged.RemoveListener(delegate {RaceDurationValueChanged() ;});
    }

    private void RaceDurationValueChanged()
    {
        string preset = _raceDurationDropdown.options[_raceDurationDropdown.value].text;
        _parameters.SetRaceDuration(preset);
    }
}
