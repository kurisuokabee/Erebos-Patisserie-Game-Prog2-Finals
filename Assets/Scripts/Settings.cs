using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public static Settings instance;
    [SerializeField] GameObject soundsPanel;
    [SerializeField] Animator animator;
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    void Awake()
    {
        if(instance == null)
		{
			instance = this;
		}
		else
		{
			Destroy(gameObject);
			return;
		}

		DontDestroyOnLoad(gameObject);
    }


    void Start()
    {   
        
        // Load saved volume settings 
        float master = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

        master = Mathf.Clamp(master, 0.0001f, 1f);
        music = Mathf.Clamp(music, 0.0001f, 1f);
        sfx = Mathf.Clamp(sfx, 0.0001f, 1f);

        

        // Update sliders
        if (masterSlider)
        {   
            masterSlider.value = master;
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        } 
        if (musicSlider)
        {   
            musicSlider.value = music;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        } 
        if (sfxSlider)
        {   
            sfxSlider.value = sfx;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        } 
        
        // Apply volumes
        ApplyVolume("MasterVolume", master);
        ApplyVolume("MusicVolume", music);
        ApplyVolume("SFXVolume", sfx);

    }
    void ApplyVolume(string parameter, float value)
    {
        // Convert linear 0–1 to decibels (-80 to 0)
        float dB = Mathf.Log10(value) * 20f;
        audioMixer.SetFloat(parameter, dB);
    }

    public void SetMasterVolume(float value)
    {
        ApplyVolume("MasterVolume", value);
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume("MusicVolume", value);
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value)
    {
        ApplyVolume("SFXVolume", value);
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
    }
    
    public void OpenPanel()
    {
        animator.SetBool("IsOpen", true);
    }

    public void ClosePanel()
    {   
        animator.SetBool("IsOpen", false);
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene("BakeryScene");
        soundsPanel.SetActive(false);
    }

}
