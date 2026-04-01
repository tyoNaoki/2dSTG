using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChainLightning : MonoBehaviour
{
    [SerializeField] LineRenderer renderer;
    [SerializeField] Texture[] textures;
    [SerializeField] float textureAnimTime = 0.1f;
    int CurrentIndex = 0;
    float CurrentAnimTime;

    private void Start()
    {
        ChangeTexture(0);
        CurrentAnimTime = textureAnimTime;
        CurrentIndex = 0;
    }

    private void Update()
    {
        if (CurrentAnimTime < 0.0f)
        {
            CurrentIndex++;
            if (CurrentIndex >= textures.Length)
            {
                CurrentIndex = 0;
            }

            ChangeTexture(CurrentIndex);
            CurrentAnimTime = textureAnimTime;
        }
        else
        {
            CurrentAnimTime -= Time.deltaTime;
        }
    }

    private void ChangeTexture(int index)
    {
        if (textures.Length <= index)
        {
            return;
        }

        renderer.material.mainTexture = textures[index];
    }
}
