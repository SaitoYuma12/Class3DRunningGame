using UnityEngine;

public class SceneButton : MonoBehaviour
{ 
    [SerializeField] private int sceneIndex;
    public void OnButtonClick()
    {
        FadeSceneLoader.instance.CallCoroutine(sceneIndex);
    }
}
