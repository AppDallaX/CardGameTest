using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [SerializeField] Text matchesText;
    [SerializeField] Text TurnsText;
    [SerializeField] GameObject TransitionPanel;
    private void Awake()
    {
        instance = this;
    }
    public void UpdateTexts(int matches,int turns)
    {
        matchesText.text = matches.ToString();
        TurnsText.text = turns.ToString();
    }
    public IEnumerator ActivateTransitionPanel()
    {
        TransitionPanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        TransitionPanel.SetActive(false);
    }
    public void NextLevel()
    {
        string path = $"Levels/Level_{CardManager.instance.levelNumber}";
        CardLevel level = Resources.Load<CardLevel>(path);
        if (level == null) return;
        StartCoroutine(ActivateTransitionPanel());
        CardManager.instance.LoadNextLevel();
    }
}
