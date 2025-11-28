using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("UI")]
    public Animator animator;
    public CanvasGroup background;
    public RectTransform resultPanel;
    public RectTransform resultText;
    public List<TextMeshProUGUI> texts = new List<TextMeshProUGUI>();

    public RectTransform resultButton;

    public List<RectTransform> rects = new List<RectTransform>();

    [Header("Effects")]
    public ParticleSystem burstFx;
    public ParticleSystem popFx;


    private List<Sequence> TextSeq =new List<Sequence>();


    public void OnClickStart()
    {
        animator.SetTrigger("Pop");

        ShowBackground();
        SetResultPanel();
        PlayPopupAnimations();
        StartCoroutine(TextMovingAnimation());
    }

    private void ShowBackground()
    {
        if (!background.gameObject.activeSelf)
            background.gameObject.SetActive(true);

        background
            .DOFade(0.6f, 0.6f)
            .SetDelay(0.5f);
    }

    private void SetResultPanel()
    {
        if (!resultPanel.gameObject.activeSelf)
            resultPanel.gameObject.SetActive(true);

        resultPanel.anchoredPosition = Vector2.zero;
        resultPanel.transform.localScale = Vector3.zero;

        resultText.transform.localScale = Vector3.zero;
        resultButton.transform.localScale = Vector3.zero;
    }

    private void PlayPopupAnimations()
    {
        popFx.Play();

        resultPanel.transform
            .DOScale(1f, 0.45f)
            .SetEase(Ease.OutBack)
            .SetDelay(0.4f);

        resultText.transform
            .DOScale(1f, 0.45f)
            .SetEase(Ease.OutBack)
            .SetDelay(1f);

        resultButton.transform
            .DOScale(1f, 0.45f)
            .SetEase(Ease.OutBack)
            .SetDelay(1.25f);
    }

    private float textStartY = 0;
    private WaitForSeconds oneCommaFiveSeconds = new WaitForSeconds(1.5f);

    private float fCommaFive = 0.5f;
    private float fCommaTwo = 0.2f;
    private int iMinusOne = -1;
    private IEnumerator PlayListSequence<T>(List<T> list, Func<int, float> getStartY, Func<int, float, Sequence> createSequence) where T : Component
    {
        int count = 0;
        while (count < list.Count)
        {
            float startY = getStartY(count);
            Sequence seq = createSequence(count, startY);

            yield return CommaOneSeconds;
            count++;
        }
    }
    public IEnumerator TextMovingAnimation()
    {
        yield return oneCommaFiveSeconds;

        yield return PlayListSequence(texts,
            getStartY: i => texts[i].transform.position.y,
            createSequence: (i, startY) =>
            {
                float targetY = startY + fCommaFive;

                Sequence seq = DOTween.Sequence();
                seq.Append(texts[i].transform.DOMoveY(targetY, fCommaTwo).SetEase(Ease.OutQuad));
                seq.Append(texts[i].transform.DOMoveY(startY, fCommaTwo).SetEase(Ease.InQuad));
                seq.SetLoops(iMinusOne).SetDelay(fCommaFive);

                TextSeq.Add(seq);
                return seq;
            });
    }

    private IEnumerator ButtonAnim()
    {
        return PlayListSequence(rects,
            getStartY: i => rects[i].transform.position.y,
            createSequence: (i, startY) =>
            {
                float targetY = startY + 1;
                float hideY = startY - (i < rects.Count / 2 ? fHideYPosTop : fHideYPosBottom);

                Sequence seq = DOTween.Sequence();

                seq.Append(rects[i].transform.DOMoveY(targetY, fCommaTwo).SetEase(Ease.OutQuad));
                seq.Append(rects[i].transform.DOMoveY(hideY,
                    i < rects.Count / fTwo ? fCommaFive : fCommaTwoFive).SetEase(Ease.InQuad));
                seq.Append(rects[i].transform.DOScale(0, 0.2f).SetEase(Ease.InBack));

                // 마지막이면 종료 애니메이션도 추가
                if (i == rects.Count - 1)
                {
                    seq.Append(resultPanel.transform.DOScale(resultPanel.transform.localScale * 1.1f, 0.3f));
                    seq.Append(resultPanel.transform.DOScale(new Vector3(resultPanel.transform.position.x, 0f), 0.1f));
                    seq.Append(background.DOFade(0f, 0.4f));
                }

                return seq;
            });
    }

    public void OnClickHidePanel()
    {
        int count = 0;
        foreach(var seq in TextSeq)
        {
            seq.Kill();
            texts[count].transform.position = new Vector3(texts[count].transform.position.x, textStartY);
            count++;
        }

        resultButton.GetComponent<Button>().enabled = false;

        StartCoroutine(ButtonAnim());
    }

    WaitForSeconds CommaOneSeconds = new WaitForSeconds(0.05f);
    private float fHideYPosTop = 8f;
    private float fTwo = 2;
    private float fHideYPosBottom = 4f;
    private float fCommaTwoFive = 0.25f;

    // Start is called before the first frame update
    void Start()
    {
        background.alpha = 0f;
        background.gameObject.SetActive(false);

        resultPanel.gameObject.SetActive(false);


    }

    // Update is called once per frame
    void Update()
    {

    }

}
