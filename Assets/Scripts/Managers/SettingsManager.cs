using NUnit.Framework.Constraints;
using System;
using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager instance;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private int frameRate;

    [Header("Pallete Shader")]
    [SerializeField] private Material palleteMaterial;
    [SerializeField] private Material fogMaterial;
    [SerializeField] private Material playerIceMaterial;
    [SerializeField] private Material waterMaterial;
    [SerializeField] private Material switchParticleMaterial;
    [SerializeField] private Material oilsMaterial;
    [SerializeField] private Material UIMaterial;
    [SerializeField] private Material laserMaterial;
    [SerializeField] private ColorPallete defaultPallete;
    [SerializeField] private float tolerance;
    public ColorPallete[] palletes;

    [HideInInspector] public Resolution[] resolutions;
    [HideInInspector] public int currentPalleteIndex;
    [HideInInspector] public bool initialized;
    public static event Action<Color> OnPalleteChange;
    public Color CurrentLightColor { get; private set; }
    public float CurrentVolume { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        resolutions = Screen.resolutions;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = frameRate;
        SetDefaultPalleteShader();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SettingsData settingsData = DataManager.instance.GetSettingsData();
        currentPalleteIndex = settingsData.currentPallete;
        if (!SetColorPallete(currentPalleteIndex))
            SetColorPallete(0);
        SetFullscreen(settingsData.isFullscreen);
        SetResolution(settingsData.resolution);
        SetVolume(settingsData.volume);
        initialized = true;
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        if (DataManager.instance != null)
            DataManager.instance.SaveFullscreenSetting(isFullscreen);
    }

    public void SetResolution(int resolutionIndex)
    {
        resolutionIndex = resolutionIndex == -1 ? GetHighestResolution() : Mathf.Clamp(resolutionIndex, 0, resolutions.Length - 1);
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        if (DataManager.instance != null)
            DataManager.instance.SaveResolutionSetting(resolutionIndex);
    }

    public void SetVolume(float volume)
    {
        CurrentVolume = volume;
        float dB = 20 * Mathf.Log10(Mathf.Max(volume, 0.0001f));
        audioMixer.SetFloat("Volume", dB);
        if (DataManager.instance != null)
            DataManager.instance.SaveVolumeSetting(volume);
    }

    public bool SetColorPallete(int palleteIndex) // returns true if seted
    {
        palleteIndex = palleteIndex == -1 ? 0 : Mathf.Clamp(palleteIndex, 0, palletes.Length - 1);
        ColorPallete pallete = palletes[palleteIndex];
        if (pallete == null)
        {
            pallete = defaultPallete;
            palleteIndex = 0;
        }
        currentPalleteIndex = palleteIndex;
        if (DataManager.instance != null)
        {
            if (!DataManager.instance.unlockedPalletes.Contains(pallete.palleteId))
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        palleteMaterial.SetColor("_New1", pallete.color1);
        palleteMaterial.SetColor("_New2", pallete.color2);
        palleteMaterial.SetColor("_New3", pallete.color3);
        palleteMaterial.SetColor("_New4", pallete.color4);
        palleteMaterial.SetColor("_New5", pallete.color5);
        palleteMaterial.SetColor("_New6", pallete.color6);
        palleteMaterial.SetColor("_New7", pallete.color7);
        fogMaterial.SetColor("_Fog_Color", pallete.color7);
        fogMaterial.SetFloat("_Opacity", pallete.iceOpacity);
        switchParticleMaterial.SetColor("_Glow_Color", pallete.color7);
        waterMaterial.SetColor("_NoiseColor", pallete.color6);
        waterMaterial.SetColor("_Color", pallete.color5);
        waterMaterial.SetColor("_Foam_Color", pallete.color7);
        playerIceMaterial.SetColor("_Ice_Color", pallete.color7);

        oilsMaterial.SetColor("_New1", pallete.color1);
        oilsMaterial.SetColor("_New2", pallete.color2);
        oilsMaterial.SetColor("_New3", pallete.color3);
        oilsMaterial.SetColor("_New4", pallete.color4);
        oilsMaterial.SetColor("_New5", pallete.color5);
        oilsMaterial.SetColor("_New6", pallete.color6);
        oilsMaterial.SetColor("_New7", pallete.color7);

        UIMaterial.SetColor("_EmptyClor", pallete.color1);
        UIMaterial.SetColor("_LiquidColor", pallete.color5);
        UIMaterial.SetColor("_SpotsColor", pallete.color6);
        UIMaterial.SetColor("_PulseColor", pallete.color7);

        laserMaterial.SetColor("_Color", pallete.color7);

        CurrentLightColor = pallete.color7;
        OnPalleteChange?.Invoke(pallete.color7);

        if (DataManager.instance != null)
            DataManager.instance.SavePalleteSetting(palleteIndex);
        return true;
    }

    public void SetPalleteById(int id)
    {
        if (DataManager.instance == null) return;
        if (DataManager.instance.unlockedPalletes.Contains(id))
        {
            int value = GetPalleteIndex(id);
            currentPalleteIndex = value == -1 ? currentPalleteIndex : value;
            SetColorPallete(currentPalleteIndex);
        }
    }

    private int GetPalleteIndex(int id)
    {
        for (int i = 0; i < palletes.Length; i++)
            if (palletes[i].palleteId == id) return i;
        return -1;
    }

    private void SetDefaultPalleteShader()
    {
        palleteMaterial.SetColor("_Original1", defaultPallete.color1);
        palleteMaterial.SetColor("_Original2", defaultPallete.color2);
        palleteMaterial.SetColor("_Original3", defaultPallete.color3);
        palleteMaterial.SetColor("_Original4", defaultPallete.color4);
        palleteMaterial.SetColor("_Original5", defaultPallete.color5);
        palleteMaterial.SetColor("_Original6", defaultPallete.color6);
        palleteMaterial.SetColor("_Original7", defaultPallete.color7);
        palleteMaterial.SetColor("_New1", defaultPallete.color1);
        palleteMaterial.SetColor("_New2", defaultPallete.color2);
        palleteMaterial.SetColor("_New3", defaultPallete.color3);
        palleteMaterial.SetColor("_New4", defaultPallete.color4);
        palleteMaterial.SetColor("_New5", defaultPallete.color5);
        palleteMaterial.SetColor("_New6", defaultPallete.color6);
        palleteMaterial.SetColor("_New7", defaultPallete.color7);
        fogMaterial.SetColor("_Fog_Color", defaultPallete.color7);
        fogMaterial.SetFloat("_Opacity", defaultPallete.iceOpacity);
        switchParticleMaterial.SetColor("_Glow_Color", defaultPallete.color7);
        waterMaterial.SetColor("_NoiseColor", defaultPallete.color6);
        waterMaterial.SetColor("_Color", defaultPallete.color5);
        waterMaterial.SetColor("_Foam_Color", defaultPallete.color7);
        palleteMaterial.SetFloat("_Tolerance", tolerance);
        playerIceMaterial.SetColor("_Ice_Color", defaultPallete.color7);

        oilsMaterial.SetColor("_New1", defaultPallete.color1);
        oilsMaterial.SetColor("_New2", defaultPallete.color2);
        oilsMaterial.SetColor("_New3", defaultPallete.color3);
        oilsMaterial.SetColor("_New4", defaultPallete.color4);
        oilsMaterial.SetColor("_New5", defaultPallete.color5);
        oilsMaterial.SetColor("_New6", defaultPallete.color6);
        oilsMaterial.SetColor("_New7", defaultPallete.color7);

        UIMaterial.SetColor("_EmptyClor", defaultPallete.color1);
        UIMaterial.SetColor("_LiquidColor", defaultPallete.color5);
        UIMaterial.SetColor("_SpotsColor", defaultPallete.color6);
        UIMaterial.SetColor("_PulseColor", defaultPallete.color7);

        laserMaterial.SetColor("_Color", defaultPallete.color7);

        CurrentLightColor = defaultPallete.color7;
        OnPalleteChange?.Invoke(defaultPallete.color7);
    }

    private int GetHighestResolution()
    {
        int highestIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
            if (resolutions[i].width * resolutions[i].height > resolutions[highestIndex].width * resolutions[highestIndex].height)
                highestIndex = i;
        return highestIndex;
    }
}