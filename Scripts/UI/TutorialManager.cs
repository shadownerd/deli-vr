using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private Transform dataPanel;
    [SerializeField] private Transform rightButton;
    [SerializeField] private Transform leftIButton;

    [SerializeField] private List<CanvasGroup> tutorialPanels;
    [SerializeField] private List<Transform> tutorialPoints;
    
    private bool isTutorialActive = true;

    private bool canMove = true;
    private int currentCanvasId = 0;
    
    private void Start()
    {
        ShowHideTutorialMenu();
    }

    public void ShowHideTutorialMenu()
    {
        if (isTutorialActive)
        {
            dataPanel.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack);
            rightButton.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack);
            leftIButton.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack);
        }
        else
        {
            dataPanel.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack);
            rightButton.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack);
            leftIButton.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack);
        }

        isTutorialActive = !isTutorialActive;
    }

    public void MoveRight()
    {
        if (canMove)
        {
            canMove = false;
            tutorialPoints[currentCanvasId].DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
            tutorialPanels[currentCanvasId].DOFade(0, 0.5f).OnComplete(() =>
            {
                if (currentCanvasId == tutorialPanels.Count - 1)
                {
                    currentCanvasId = 0;
                }
                else
                {
                    currentCanvasId++;
                }
                
                tutorialPoints[currentCanvasId].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
                tutorialPanels[currentCanvasId].DOFade(1, 0.5f).OnComplete(() =>
                {
                    canMove = true;
                });
            });
        }
    }

    public void MoveLeft()
    {
        if (canMove)
        {
            canMove = false;
            tutorialPoints[currentCanvasId].DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
            tutorialPanels[currentCanvasId].DOFade(0, 0.5f).OnComplete(() =>
            {
                if (currentCanvasId == 0)
                {
                    currentCanvasId = tutorialPanels.Count - 1;
                }
                else
                {
                    currentCanvasId--;
                }
                
                tutorialPoints[currentCanvasId].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
                tutorialPanels[currentCanvasId].DOFade(1, 0.5f).OnComplete(() =>
                {
                    canMove = true;
                });
            });
        }
    }
}
