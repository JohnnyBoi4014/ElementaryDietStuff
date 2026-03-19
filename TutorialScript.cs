using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public TextMeshProUGUI canvasTxt;

    public void changeTxtCookie()
    {
        canvasTxt.text = "$1. contains 20 carbs, 8 fats, 1 protein, and -2 hydration";
    }
    public void changeTxtApple()
    {
        canvasTxt.text = "40 cents. contains 25 carbs, 1 fats, 1 protein, and 5 hydration";
    }
}
