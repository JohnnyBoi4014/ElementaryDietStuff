using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void resetGame()
    {
        SceneManager.LoadScene(3);
    }
    public void runTutorial()
    {
        SceneManager.LoadScene(4);
    }
    public void loadMenu()
    {
        SceneManager.LoadScene(0);
    }
}
