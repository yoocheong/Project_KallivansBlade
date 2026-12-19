using UnityEngine;
using UnityEngine.UI;

public class StaminaBarView : MonoBehaviour
{
    // === 필드 ===
    [SerializeField] private GameObject _staminaSource;
    [SerializeField] private Image _fillImage;

    private IStaminaNotifier _staminaNotifier;

    private void Awake()
    {
        if (_staminaSource == null)
        {
            Debug.LogError("GameObject is not assigned.", this);
            enabled = false;
        }

        if (_fillImage == null)
        {
            Debug.LogError("Image is not assigned.", this);
            enabled = false;
        }

        _staminaNotifier = _staminaSource.GetComponent<IStaminaNotifier>();
    }

    private void Start()
    {
        UpdateFill(_staminaNotifier.CurrentStamina, _staminaNotifier.MaxStamina);
    }

    private void OnEnable()
    {
        _staminaNotifier.StaminaChanged += OnStaminaChanged;
    }

    private void OnDisable()
    {
        _staminaNotifier.StaminaChanged -= OnStaminaChanged;
    }

    private void OnStaminaChanged(float current, float max)
    {
        UpdateFill(current, max);
    }

    private void UpdateFill(float current, float max)
    {
        _fillImage.fillAmount = current / max;
    }

}
