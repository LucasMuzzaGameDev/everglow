using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(CanvasGroup))]
public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Motion")]
    [SerializeField] private float riseDistance = 1f;
    [SerializeField] private float horizontalSpread = 0.4f;
    [SerializeField] private float duration = 0.7f;

    [Header("Pop")]
    [SerializeField] private float popScale = 1.4f;
    [SerializeField] private float popDuration = 0.12f;
    [SerializeField] private float critScale = 1.5f;

    private IObjectPool<DamageNumber> pool;
    private Sequence sequence;

    public void Init(IObjectPool<DamageNumber> owner) => pool = owner;

    public void Play(Vector3 worldPos, float amount, Color color, bool crit)
    {
        sequence?.Kill();

        text.text = Mathf.RoundToInt(amount).ToString();
        text.color = color;
        canvasGroup.alpha = 1f;
        transform.position = worldPos;
        transform.localScale = Vector3.zero;

        float baseScale = crit ? critScale : 1f;
        Vector3 end = worldPos + new Vector3(
            Random.Range(-horizontalSpread, horizontalSpread), riseDistance, 0f);

        sequence = DOTween.Sequence();
        sequence.Insert(0f, transform.DOScale(baseScale * popScale, popDuration).SetEase(Ease.OutBack));
        sequence.Insert(popDuration, transform.DOScale(baseScale, popDuration));
        sequence.Insert(0f, transform.DOMove(end, duration).SetEase(Ease.OutCubic));
        sequence.Insert(duration * 0.5f, canvasGroup.DOFade(0f, duration * 0.5f));
        sequence.OnComplete(() => pool.Release(this));
    }

    private void OnDisable()
    {
        sequence?.Kill();
    }
}