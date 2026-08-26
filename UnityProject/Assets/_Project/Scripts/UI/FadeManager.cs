using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;
    public Image fadeImage;
    public float fadeDuration = 0.8f;
    void Awake(){ if(Instance==null) Instance=this; else Destroy(gameObject); DontDestroyOnLoad(gameObject); }
    public void FadeTeleport(Transform player, Transform dest)
    {
        StartCoroutine(FadeRoutine(player, dest));
    }
    IEnumerator FadeRoutine(Transform player, Transform dest)
    {
        float t=0;
        while(t<fadeDuration/2){ t+=Time.deltaTime; if(fadeImage!=null) fadeImage.color = new Color(0,0,0, t/(fadeDuration/2)); yield return null; }
        player.position = dest.position;
        t=0;
        while(t<fadeDuration/2){ t+=Time.deltaTime; if(fadeImage!=null) fadeImage.color = new Color(0,0,0, 1 - t/(fadeDuration/2)); yield return null; }
    }
}
