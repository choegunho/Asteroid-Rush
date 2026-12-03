using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GoldChangeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private float _moveDistance = 50f;

    private GoldChangeUIPool _pool;
    private RectTransform _rectTransform;
    private Vector2 _startPosition;
    private Vector2 _originPosition;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _originPosition = _rectTransform.anchoredPosition;
    }

    public void Initialize(GoldChangeUIPool pool)
    {
        _pool = pool;
    }

    public void Show(int amount)
    {
        StopAllCoroutines();

        _startPosition = _originPosition;
        _rectTransform.anchoredPosition = _startPosition;

        Color color = _text.color;

        _text.text = amount > 0 ? $"+{amount}" : amount.ToString();
        _text.color = amount > 0 ? Color.green : Color.red;

        color.a = 1f;

        gameObject.SetActive(true);
        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine()
    {
        float elapsed = 0f;

        Color color = _text.color;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float time = elapsed / _duration;

            _rectTransform.anchoredPosition = _startPosition + Vector2.up * (_moveDistance * time);

            color.a = 1f - time;
            _text.color = color;

            yield return null;
        }

        _pool.Release(this);
    }
}
