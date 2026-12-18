using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private Transform audioPanel;
    [SerializeField] private Transform creditsPanel;
    [SerializeField] private Transform aboutPanel;

    private Transform lastOpenedPanel = null;
    private bool canClickButtons = true;

    public void OnRestartButtonPressed()
    {
        canClickButtons = false;
        SceneTransitionManager.singleton.GoToSceneAsync(0);
    }

    public void OpenAudioPanel()
    {
        if (!canClickButtons)
        {
            return;
        }

        if (lastOpenedPanel == audioPanel)
        {
            ClosePanels();
            return;
        }

        canClickButtons = false;

        if (lastOpenedPanel != null)
        {
            CloseAndOpenPanel(audioPanel);
        }
        else
        {
            OpenPanels(audioPanel);
        }
    }

    public void OpenCreditsPanel()
    {
        if (!canClickButtons)
        {
            return;
        }
        
        if (lastOpenedPanel == audioPanel)
        {
            ClosePanels();
            return;
        }

        canClickButtons = false;

        if (lastOpenedPanel != null)
        {
            CloseAndOpenPanel(creditsPanel);
        }
        else
        {
            OpenPanels(creditsPanel);
        }
    }

    public void OpenAboutPanel()
    {
        if (!canClickButtons)
        {
            return;
        }
        
        if (lastOpenedPanel == audioPanel)
        {
            ClosePanels();
            return;
        }

        canClickButtons = false;

        if (lastOpenedPanel != null)
        {
            CloseAndOpenPanel(aboutPanel);
        }
        else
        {
            OpenPanels(aboutPanel);
        }
    }

    private void CloseAndOpenPanel(Transform nextPanel)
    {
        lastOpenedPanel.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack).OnComplete(() =>
        {
            lastOpenedPanel = nextPanel;
            lastOpenedPanel.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                canClickButtons = true;
            });
        });
    }

    private void OpenPanels(Transform nextPanel)
    {
        lastOpenedPanel = nextPanel;
        lastOpenedPanel.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            canClickButtons = true;
        });
    }
    
    private void ClosePanels()
    {
        lastOpenedPanel.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack).OnComplete(() =>
        {
            canClickButtons = true;
        });
        lastOpenedPanel = null;
    }
}
