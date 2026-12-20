using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip buttonClickClip;
    public AudioClip backgroundMusicClip;

    [Header("UI")]
    public Image fadeImage;
    public GameObject howToPlayPanel;

    [Header("Blade Style")]
    public GameObject bladeStylePanel;
    public TextMeshProUGUI bladeStyleButtonText;
    public Image firePreview;
    public Image waterPreview;
    public Image metalPreview;
    public TextMeshProUGUI currentStyleLabel;

    private void Start()
    {
        Time.timeScale = 1f;

        if (musicSource != null && backgroundMusicClip != null)
        {
            musicSource.clip = backgroundMusicClip;
            musicSource.loop = true;
            musicSource.volume = 0.4f;
            musicSource.Play();
        }

        if (fadeImage != null)
        {
            fadeImage.color = Color.clear;
            fadeImage.raycastTarget = false;
        }

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (bladeStylePanel != null)
            bladeStylePanel.SetActive(false);

        UpdateBladeStyleUI();
    }

    public void OnPlayButton()
    {
        PlayClickSound();
        StartCoroutine(StartGameSequence());
    }

    public void OnHowToPlayButton()
    {
        PlayClickSound();
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    public void OnCloseHowToPlay()
    {
        PlayClickSound();
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    public void OnQuitButton()
    {
        PlayClickSound();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void OnBladeStyleButton()
    {
        PlayClickSound();
        if (bladeStylePanel != null)
            bladeStylePanel.SetActive(true);
    }

    public void OnCloseBladeStylePanel()
    {
        PlayClickSound();
        if (bladeStylePanel != null)
            bladeStylePanel.SetActive(false);
    }

    public void OnSelectFire()
    {
        PlayClickSound();
        SelectStyle(BladeStyle.Fire);
    }

    public void OnSelectWater()
    {
        PlayClickSound();
        SelectStyle(BladeStyle.Water);
    }

    public void OnSelectMetal()
    {
        PlayClickSound();
        SelectStyle(BladeStyle.Metal);
    }

    private void SelectStyle(BladeStyle style)
    {
        BladeStyleData.SaveStyle(style);
        UpdateBladeStyleUI();
    }

    private void UpdateBladeStyleUI()
    {
        BladeStyle current = BladeStyleData.GetSavedStyle();
        string name = BladeStyleData.GetDisplayName(current);
        Color uiColor = BladeStyleData.GetUIColor(current);

        if (bladeStyleButtonText != null)
            bladeStyleButtonText.text = "Blade: " + name;

        if (currentStyleLabel != null)
        {
            currentStyleLabel.text = "Current: " + name;
            currentStyleLabel.color = uiColor;
        }

        SetPreviewHighlight(firePreview, current == BladeStyle.Fire);
        SetPreviewHighlight(waterPreview, current == BladeStyle.Water);
        SetPreviewHighlight(metalPreview, current == BladeStyle.Metal);
    }

    private void SetPreviewHighlight(Image img, bool selected)
    {
        if (img == null) return;
        Color c = img.color;
        c.a = selected ? 1f : 0.4f;
        img.color = c;
    }

    private void PlayClickSound()
    {
        if (sfxSource != null && buttonClickClip != null)
            sfxSource.PlayOneShot(buttonClickClip, 0.8f);
    }

    private IEnumerator StartGameSequence()
    {
        if (sfxSource != null && buttonClickClip != null)
            sfxSource.PlayOneShot(buttonClickClip, 1f);

        float elapsed = 0f;
        float duration = 0.8f;

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            if (fadeImage != null)
                fadeImage.color = Color.Lerp(Color.clear, Color.black, t);
            if (musicSource != null)
                musicSource.volume = Mathf.Lerp(0.4f, 0f, t);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.3f);
        SceneManager.LoadScene("SampleScene");
    }
}
