
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public string sceneName;
    public Animator transition;

    public void ChangeToScene()
    {
        //starts the function LoadLevel
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        //sets the trigger for the transtion animation
        transition.SetTrigger("Start");
        //waits 2 seconds before continuing 
        yield return new WaitForSeconds(1.8f);
        //loads level with the string of scenename
        SceneManager.LoadScene(sceneName);
    }
}
