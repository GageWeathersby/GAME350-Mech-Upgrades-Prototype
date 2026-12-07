using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Data;
using UnityEditor.EditorTools;
using UnityEngine.InputSystem.XR.Haptics;

public class ButtonProperties : MonoBehaviour
{

    // 1. Define a custom structure to hold the name and properties for each state
    [System.Serializable]
    public struct ButtonStateData
    {


        public string buttonName;

        public int buttonHealth;
        
        public int buttonDamage;

        public int buttonArmor;

        public int buttonSpeed;

        public Color buttonColor;
        public Sprite buttonSprite;
        public bool isInteractable;
    }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI _statsText;

    [Header("Data Array")]
    [SerializeField] private ButtonStateData[] states;

    //static event that is shared across all things with ButtonProperties script
    private static event Action OnAnyButtonClicked;

    private Button _button;
    private Image _buttonImage;
    private TextMeshProUGUI _buttonText;
    private int _currentIndex = 0;
    //checks to see if every index of array has been cycled
    private bool _isFinished = false;



    private void Awake()
    {
        // Cache components on the button and its child text object
        _button = GetComponent<Button>();
        _buttonImage = GetComponent<Image>();
        //finds main label in button itself
        _buttonText = GetComponentInChildren<TextMeshProUGUI>();

   
        Debug.Log("Awake fucntion works");
    }

    private void OnEnable()
    {
        // Listen for when ANY button in this group is clicked
        OnAnyButtonClicked += CycleToNextState;
    }

    private void OnDisable()
    {
        // Unsubscribe when disabled/destroyed to prevent memory leaks
        OnAnyButtonClicked -= CycleToNextState;
    }

    private void Start()
    {
        // Initialize the button with the first element in the array
        if (states != null && states.Length > 0)
        {
            ApplyState(states[0]);
            Debug.Log("start fucntion works");
        }

        // Subscribe to the click event
        _button.onClick.AddListener(HandleLocalClick);
    }

    //this function ONLY runs on the specific clicked button
    private void HandleLocalClick()
    {
        if (states == null || states.Length == 0) return;

        // 1. Add ONLY the clicked button's current state stats to StatsManager
        ButtonStateData clickedState = states[_currentIndex];

        if (StatsManager.Instance != null)
        {
            StatsManager.Instance.health += clickedState.buttonHealth;
            StatsManager.Instance.damage += clickedState.buttonDamage;
            StatsManager.Instance.armor += clickedState.buttonArmor;
            StatsManager.Instance.speed += clickedState.buttonSpeed;

            Debug.Log($"Clicked {clickedState.buttonName}! HP: {StatsManager.Instance.health}, Damage: {StatsManager.Instance.damage}, Armor: {StatsManager.Instance.armor}, Speed: {StatsManager.Instance.speed}");
        }

        // 2. Tell ALL buttons to advance to their next state
        OnAnyButtonClicked?.Invoke();
    }

    // Runs on ALL three buttons when the event fires
    private void CycleToNextState()
    {
        if (_isFinished || states == null || states.Length == 0) return;

        _currentIndex++;

        // Check if we have moved past the final state in the array
        if (_currentIndex >= states.Length)
        {
            _isFinished = true;
            _button.interactable = false;

            if (_statsText != null)
            {
                _statsText.text = "";
            }

            return;
        }

        ApplyState(states[_currentIndex]);
    }

    private void ApplyState(ButtonStateData data)
    {
        gameObject.name = data.buttonName;

        // 1. Display ONLY the name inside the button
        if (_buttonText != null)
        {
            _buttonText.text = data.buttonName;
        }

        // 2. Display ONLY the non-zero stats with green/red rich text colors
        if (_statsText != null)
        {
            string statsDisplay = "";

            statsDisplay += FormatStat(data.buttonHealth, "HP");
            statsDisplay += FormatStat(data.buttonDamage, "Damage");
            statsDisplay += FormatStat(data.buttonArmor, "Armor");
            statsDisplay += FormatStat(data.buttonSpeed, "Speed");

            _statsText.text = statsDisplay.TrimEnd();
        }

        _button.interactable = data.isInteractable;
    }

    private string FormatStat(int value, string statName)
    {
        if (value == 0) return "";

        // Green hex for positive, Red hex for negative
        string hexColor = value > 0 ? "#4ADE80" : "#F87171";

        return $"<color={hexColor}>{value:+#;-#;0} {statName}</color>\n";
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(HandleLocalClick);
        }
    }
}