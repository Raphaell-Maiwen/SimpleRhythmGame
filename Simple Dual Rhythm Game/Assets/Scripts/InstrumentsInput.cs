using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class InstrumentsInput : MonoBehaviour
{
    [SerializeField] protected Parameters _parameters;
    [SerializeField] protected RegisteredKeyboards _registeredKeyboards;
    [SerializeField] protected PlayerInput _playerInput;
    protected PauseMenu _pauseMenu;
    protected PlayersManager _playersManager;

    protected InputMode _inputMode;
    private bool fKeysOn;
    private bool _keyboardsAlreadyRegistered;
    
    //<DeviceID, PlayerID>
    private Dictionary<int, int> deviceMapping = new Dictionary<int, int>();

    //<Player ID, <Note ID, PressedOrNot>>
    Dictionary<int, Dictionary<int, bool>> keytarChord;

    bool registeringKeyboards;

    public Action<int, int> OnFretPressed;
    public Action<int, int> OnFretReleased;
    private readonly bool[] _isEnterKeyDown = new bool[2];

    public void Init(PlayersManager playersManager, PauseMenu pauseMenu)
    {
        _playersManager = playersManager;
        _pauseMenu = pauseMenu;
    }

    protected virtual void Awake()
    {
        _inputMode = _parameters.inputMode;
        
        //Making sure a device doesn't join if it's not supposed to (and doesn't prevent right devices to join)
        if (_inputMode == InputMode.keytar)
        {
            SetUpKeytars();
            OnFretPressed = null;
            OnFretReleased = null;
        }
        else
        {            
            if (_inputMode == InputMode.gamepad && typeof(Keyboard) == _playerInput.devices[0].GetType())
            {
                Destroy(gameObject);
            }
            else if (_inputMode == InputMode.keyboard && typeof(Gamepad) == _playerInput.devices[0].GetType())
            {
                Destroy(gameObject);
            }
            
            SetUpPlayerInput();
        }
    }

    protected virtual void Start()
    {
        if (_keyboardsAlreadyRegistered)
        {
            GameObject.FindObjectOfType<GameManager>().startGame?.Invoke();
            _playersManager.ShowPressInputToJoin(0);
        }

        if (_inputMode == InputMode.keytar && GetComponent<InputRedirector>() == null)
        {
            SetUpInputRedirector(ProcessKeytarInput);
        }
    }

    private void SetUpKeytars()
    {
        if (_registeredKeyboards.KeyboardsDeviceIDList.Count == 0)
        {
            registeringKeyboards = true;
        }
        else
        {
            foreach (var keyboard in _registeredKeyboards.KeyboardsDeviceIDList)
            {
                deviceMapping.Add(keyboard, deviceMapping.Count);
            }

            _keyboardsAlreadyRegistered = true;
        }

        fKeysOn = _parameters.fKeysOn;
            
        keytarChord = new Dictionary<int, Dictionary<int, bool>>()
        {
            {
                0, new Dictionary<int, bool>()
                {
                    {0, false},
                    {1, false},
                    {2, false},
                    {3, false}
                }
            },
            {
                1, new Dictionary<int, bool>()
                {
                    {0, false},
                    {1, false},
                    {2, false},
                    {3, false}
                }
            }
        };
    }

    protected void SetUpInputRedirector(Func<int, int, bool, bool> onKeyPressedAction)
    {
        //Maybe we'll need to straight up pass the function
        var inputRedirector = gameObject.AddComponent<InputRedirector>();
        inputRedirector.Init(onKeyPressedAction);
    }

    private void SetUpPlayerInput()
    {
        if (_inputMode == InputMode.keyboard) _playerInput.SwitchCurrentActionMap("Arrows");
        else _playerInput.SwitchCurrentActionMap("Controller");
    }

    //Gamepad Inputs
    private void OnSouth() {
        _playersManager.ProcessInput(_playerInput.playerIndex, 0);
    }

    private void OnWest() {
        _playersManager.ProcessInput(_playerInput.playerIndex, 1);
    }

    private void OnEast() {
        _playersManager.ProcessInput(_playerInput.playerIndex, 2);
    }

    private void OnNorth() {
        _playersManager.ProcessInput(_playerInput.playerIndex, 3);
    }

    //Player 1 Keyboard Inputs
    private void OnS() {
        _playersManager.ProcessInput(0, 0);
    }

    private void OnA() {
        _playersManager.ProcessInput(0, 1);
    }

    private void OnD() {
        _playersManager.ProcessInput(0, 2);
    }

    private void OnW() {
        _playersManager.ProcessInput(0, 3);
    }

    //Player 2 Keyboard Inputs
    private void OnDown() {
        _playersManager.ProcessInput(1, 0);
    }

    private void OnLeft() {
        _playersManager.ProcessInput(1, 1);
    }

    private void OnRight() {
        _playersManager.ProcessInput(1, 2);
    }

    private void OnUp() {
        _playersManager.ProcessInput(1, 3);
    }

    private void OnR() {
        _playersManager.ProcessInput(-1,-1);
    }

    public bool ProcessKeytarInput(int device, int key, bool pressed)
    {
        if (registeringKeyboards)
        {
            RegisterKeyboard(device);
            return true;
        }

        if (!deviceMapping.TryGetValue(device, out var player))
            return false;

        //If we press enter
        if (key == 13)
        {
            if (pressed)
            {
                if (!_isEnterKeyDown[player])
                {
                    bool playedAtLeastOneNote = false;
                    
                    _isEnterKeyDown[player] = true;
                    foreach (var note in keytarChord[player].Keys)
                    {
                        if (keytarChord[player][note])
                        {
                            _playersManager.ProcessInput(player, note);
                            playedAtLeastOneNote = true;
                        }
                    }

                    return playedAtLeastOneNote;
                }
            }
            else
            {
                _isEnterKeyDown[player] = false;
            }
        }
        else if (pressed && key == 27)
        {
            _pauseMenu.TogglePauseMenuUI();
            return true;
        }
        //Press R : reset
        else if (pressed && key == 82)
        {
            _playersManager.ProcessInput(player, -1);
            return true;
        }
        else if (!fKeysOn)
        {
            //If right-handed
            //Way to not make that check everytime?
            if (!_playersManager.IsPlayerLeftHanded(player))
            {
                //TODO: Expand to 53
                if (key > 48 && key < 53)
                {
                    keytarChord[player][key % 49] = pressed;
                    if (pressed)
                    {
                        OnFretPressed?.Invoke(key % 49, player);
                    }
                    else
                    {
                        OnFretReleased?.Invoke(key % 49, player);
                    }
                }
            }
            else
            {
                bool isFretKey = false;
                int fretCode = -1;
                
                switch (key)
                {
                    case 90:
                        isFretKey = true;
                        fretCode = 0;
                        break;
                    case 88:
                        isFretKey = true;
                        fretCode = 1;
                        break;
                    case 67:
                        isFretKey = true;
                        fretCode = 2;
                        break;
                    case 86:
                        isFretKey = true;
                        fretCode = 3;
                        break;
                }

                if (isFretKey)
                {
                    keytarChord[player][fretCode] = pressed;
                    if (pressed)
                    {
                        OnFretPressed?.Invoke(fretCode, player);
                    }
                    else
                    {
                        OnFretReleased?.Invoke(fretCode, player);
                    }
                }
            }
        }
        else
        {
            //TODO: Expand to 116
            if (key > 111 && key < 116)
            {
                keytarChord[player][key % 112] = pressed;
                if (pressed)
                {
                    OnFretPressed?.Invoke(key % 112, player);
                }
                else
                {
                    OnFretReleased?.Invoke(key % 112, player);
                }
            }
        }

        return false;
    }

    public void TogglePause(bool paused)
    {
        if (paused)
        {
            _playerInput.SwitchCurrentActionMap("UI");
        }
        else
        {
            //TODO: support other control schemes
            _playerInput.SwitchCurrentActionMap("Arrows");
        }
    }

    private void RegisterKeyboard(int device)
    {
        if (!deviceMapping.ContainsKey(device))
        {
            deviceMapping.Add(device, deviceMapping.Count);
            _registeredKeyboards.AddKeyboard(device);
        }

        if (deviceMapping.Count == 2)
        {
            registeringKeyboards = false;
            GameObject.FindObjectOfType<GameManager>().startGame?.Invoke();
            _playersManager.ShowPressInputToJoin(0);
        }
        else
        {
            _playersManager.ShowPressInputToJoin(2);
        }
    }
    
    void OnApplicationQuit()
    {
        _registeredKeyboards.ClearKeyboards();
    }
}