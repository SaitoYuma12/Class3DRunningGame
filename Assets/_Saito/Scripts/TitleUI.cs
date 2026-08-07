using UnityEngine;

public class TitleUI : MonoBehaviour
{
    public FadeSceneLoader fadeSceneLoader;

    public void OnIngameButtonClick()
    {
        fadeSceneLoader.CallCoroutine(1);
    }
}
