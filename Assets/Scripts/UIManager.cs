using UnityEngine;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _boostText;
    [SerializeField] private GameObject _collectedText;
    [SerializeField] private GameObject _deliveredText;
    private Coroutine _blinkCoroutine;

    void Start()
    {
        if (_boostText == null || _collectedText == null || _deliveredText == null)
        {
            Debug.LogError("UIManager: Text is not assigned in Inspector!");
            return;
        }

        _collectedText.SetActive(false);
        _deliveredText.SetActive(false);
        _boostText.SetActive(false);
    }

    // public API: show blink for `duration` seconds
    public void ShowBoostText(float duration = 1f)
    {
        StartBlink(_boostText, duration);
    }

    public void ShowCollectedText(float duration = 1f)
    {
        StartBlink(_collectedText, duration);
    }

    public void ShowDeliveredText(float duration = 1f)
    {
        StartBlink(_deliveredText, duration);
    }
    private void StartBlink(GameObject target, float duration)
    {
        if (target == null) return;

        if (_blinkCoroutine != null)
        {
            StopCoroutine(_blinkCoroutine);
        }

        _blinkCoroutine = StartCoroutine(BlinkText(target, duration));
    }

    IEnumerator BlinkText(GameObject target,float duration)
    {
        float endTime = Time.time + duration;
        // ensure starts visible
        while (Time.time < endTime)
        {
            target.SetActive(true);
            yield return new WaitForSeconds(0.25f);

            target.SetActive(false);
            yield return new WaitForSeconds(0.25f);
        }

        target.SetActive(false);
        _blinkCoroutine = null;
    }
}
