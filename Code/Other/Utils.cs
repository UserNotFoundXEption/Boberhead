using Blender.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public static class Utils
{
    public static void FixShader(GameObject obj)
    {
        SpriteRenderer spriteRenderer = obj.GetComponent<SpriteRenderer>();
        Shader errorShader = Shader.Find("Hidden/InternalErrorShader");
        Shader defaultShader = Shader.Find("Sprites/Default");
        if (spriteRenderer != null && spriteRenderer.material.shader == errorShader)
        {
            spriteRenderer.material = new Material(defaultShader);
        }
    }

    public static AudioSource PlayCustomSfx(AudioClip audioClip, float multiplier, bool isMusic = false)
    {
        AudioSource audioSource = levelSelf.gameObject.AddComponent<AudioSource>();
        PlayClip(audioSource, audioClip, multiplier, isMusic);
        return audioSource;
    }

    private static void PlayClip(AudioSource audioSource, AudioClip audioClip, float multiplier, bool isMusic)
    {
        if (audioSource != null && audioClip != null)
        {
            audioSource.clip = audioClip;
            audioSource.volume = multiplier * GetSfxVolumeMultiplier(isMusic);
            audioSource.Play();
        }

        levelSelf.StartCoroutine(customSfx_cr(audioSource));
    }

    private static IEnumerator customSfx_cr(AudioSource audioSource)
    {
        yield return CupheadTime.WaitForSeconds(levelSelf, 30f);
        if (audioSource != null && !audioSource.loop)
        {
            GameObject.Destroy(audioSource);
        }
    }

    public static float GetSfxVolumeMultiplier(bool isMusic)
    {
        float masterVolume = VolumeToMultiplier(AudioManager.masterVolume);
        if (isMusic)
        {
            float musicVolume = VolumeToMultiplier(AudioManager.bgmOptionsVolume);
            return masterVolume * musicVolume;
        }
        else
        {
            float sfxVolume = VolumeToMultiplier(AudioManager.sfxOptionsVolume);
            return masterVolume * sfxVolume;
        }
    }

    private static float VolumeToMultiplier(float volume)
    {
        if (volume == -80f)
        {
            return 0f;
        }
        else
        {
            return Mathf.Pow(10f, volume / 20f);
        }
    }

    public static void LoadCustomAsset(string path)
    {
        AssetHelper.AddPersistentPath(AssetHelper.LoaderType.Single, path);
    }

    public static Level levelSelf;
    public static readonly string spritesAtlasPath = "Boberhead:sprites\\sprites";
}
