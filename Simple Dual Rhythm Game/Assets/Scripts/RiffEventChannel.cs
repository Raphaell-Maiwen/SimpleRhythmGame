using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RiffEventChannel", menuName = "ScriptableObjects/RiffEventChannel", order = 1)]
public class RiffEventChannel : ScriptableObject
{
    public Action OnRiffManagerInitiated;

    public void RiffManagerInitiated()
    {
        OnRiffManagerInitiated?.Invoke();
    }
}
