using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreKeeper : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByBuildIndex(0))
        {
            PlayerPrefs.SetInt("difficulty", 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setEasy()
    {
        PlayerPrefs.SetInt("difficulty", 1);
    }
    public void setNormal()
    {
        PlayerPrefs.SetInt("difficulty", 2);
    }
    public void setExpert()
    {
        PlayerPrefs.SetInt("difficulty", 3);
    }
    public void setImpossible()
    {
        PlayerPrefs.SetInt("difficulty", 4);
    }
}
