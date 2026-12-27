using NaughtyAttributes;

using UnityEngine;
using UnityEngine.Events;

public class Count : MonoBehaviour
{
    private const string FOLDOUT_EVENTS = "Events";

    [SerializeField] private int _startValue = 0;
    [SerializeField] private int _targetValue = 10;
    [SerializeField] private bool _clampValueOnCompletion = true;
    [SerializeField] private bool _enableCountingAfterCompletion;
    [Foldout(FOLDOUT_EVENTS)] public UnityEvent<int> onValueChanged;
    [Foldout(FOLDOUT_EVENTS)] public UnityEvent onComplete;
    [Foldout(FOLDOUT_EVENTS)] public UnityEvent onIncomplete;

    private int _currentValue;
    private bool _isCompleted;
    
    public int TargetValue => _targetValue;

    private void Start()
    {
        _currentValue = _startValue;
    }

    /// <summary>
    /// Modifies the current value by the given modifier. Calls completion if value surpasses the target value.
    /// </summary>
    /// <param name="modifier">Modifier added to the value</param>
    public void ModifyValue(int modifier)
    {
        if (_isCompleted && !_enableCountingAfterCompletion)
            return;

        var previousValue = _currentValue;
        
        _currentValue += modifier;

        if((previousValue < _targetValue && _currentValue >= _targetValue) 
            || (previousValue > _targetValue && _currentValue <= _targetValue))
        {
            if(!_isCompleted)
                Complete();
        }
        else if(_isCompleted)
        {
            _isCompleted = false;
            onIncomplete?.Invoke();
        }
        
        onValueChanged?.Invoke(_currentValue);
    }

    /// <summary>
    /// Adds positive value to the current one.
    /// </summary>
    /// <param name="value">Positive value added to the current one</param>
    public void Add(int value) => ModifyValue(value);
    public void Add() => Add(1);

    /// <summary>
    /// Add negative value to the current one.
    /// </summary>
    /// <param name="value">Negative value added to the current one</param>
    public void Subtract(int value) => ModifyValue(-value);
    public void Subtract() => Subtract(1);

    /// <summary>
    /// Tries to move current value <paramref name="stepsCount"/> steps towards the target value.
    /// </summary>
    /// <param name="stepsCount"></param>
    public void StepTo(int stepsCount) => ModifyValue(Mathf.RoundToInt(Mathf.Sign(_targetValue - _currentValue)) * stepsCount);
    public void StepTo() => StepTo(1);

    /// <summary>
    /// Tries to move current value <paramref name="stepsCount"/> steps backwards the target value.
    /// </summary>
    /// <param name="stepsCount"></param>
    public void StepFrom(int stepsCount) => ModifyValue(Mathf.RoundToInt(Mathf.Sign(_targetValue - _currentValue)) * stepsCount);
    public void StepFrom() => StepFrom(1);

    /// <summary>
    /// Called on completion of the counting.
    /// </summary>
    private void Complete()
    {
        _isCompleted = true;
        onComplete?.Invoke();

        if(_clampValueOnCompletion)
        {
            _currentValue = _targetValue;
        }
    }
}
