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
            return;
        }

        _staminaNotifier = _staminaSource.GetComponent<IStaminaNotifier>();

        if (_staminaNotifier == null)
        {
            Debug.LogError("IStaminaNotifier is missing.", this);
            enabled = false;
            return;
        }

        if (_fillImage == null)
        {
            Debug.LogError("Image is not assigned.", this);
            enabled = false;
            return;
        }
    }

    // 이벤트 구독
    private void OnEnable()
    {
        _staminaNotifier.StaminaChanged += OnStaminaChanged;
    }

    private void Start()
    {
        UpdateFill(_staminaNotifier.CurrentStamina, _staminaNotifier.MaxStamina);
    }

    // 이벤트 구독 해제
    private void OnDisable()
    {
        if (_staminaNotifier != null)
        {
            _staminaNotifier.StaminaChanged -= OnStaminaChanged;
        }
    }

    // 스태미나가 바뀌면 호출되는 메서드
    private void OnStaminaChanged(float current, float max)
    {
        UpdateFill(current, max);
    }

    // 실제 적용 메서드
    private void UpdateFill(float current, float max)
    {
        _fillImage.fillAmount = current / max;
    }

}
