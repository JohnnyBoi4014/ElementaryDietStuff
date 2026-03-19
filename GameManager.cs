using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int day = 0;
    public TextMeshProUGUI dayTxt;
    
    // Start is called before the first frame update
    void Start()
    {
        money = 500;
        day = 1;
        dayTxt.text = "Day: " + day;
    }

    // Update is called once per frame
    void Update()
    {
        if (money >= 100)
        {
            if (money%100 == 0)
            {
                moneyTxt.text = "$" + (money / 100);
            }
            else
            {
                moneyTxt.text = "$" + (money / 100) + "." + (money % 100) + "¢";
            }
            //moneyTxt.text = "$" + (money / 100) + " " + (money % 100) + "¢";
        }
        else
        {
            moneyTxt.text = "" + money + "¢";
        }

        //moneyTxt.text = "" + money + "¢";

        playerProteinTxt.text = "Protein: " + ((playerProtein * 100)/60).ToString() + "%";
        playerCarbohydratesTxt.text = "Carbs: " + ((playerCarbohydrates * 100)/450).ToString() + "%";
        playerFatTxt.text = "Fats: " + (playerFat).ToString() + "%";
        playerHydrationTxt.text = "Hydration: " + (playerHydration).ToString() + "%";

        if (playerProtein > 60)
        {
            playerProtein = 60;
            
            playerFat -= 10;
            playerHydration -= 10;
        }
        if (playerCarbohydrates > 450)
        {
            playerCarbohydrates = 450;
            
            playerHydration -= 10;
        }
        if (playerFat > 100)
        {
            playerFat = 100;
            
            playerHydration -= 10;
        }
        if (playerHydration > 100)
        {
            playerHydration = 90;
            
            playerProtein -= 6;
            playerCarbohydrates -= 45;
            playerFat -= 10;
        }
    }
    public int money;
    public TextMeshProUGUI moneyTxt;

    public int playerProtein;
    public int playerCarbohydrates;
    public int playerFat;
    public int playerHydration;

    public TextMeshProUGUI playerProteinTxt;
    public TextMeshProUGUI playerCarbohydratesTxt;
    public TextMeshProUGUI playerFatTxt;
    public TextMeshProUGUI playerHydrationTxt;

    public void increaseDay()
    {
        day++;
        dayTxt.text = "Day: " + day;

        /*
        //Random.Range( 9, 16 );

        playerProtein -= Random.Range(9, 16);
        //15% = 9, 25% = 15

        playerCarbohydrates -= Random.Range(68, 114);
        //15% = 68, 25% = 113

        playerFat -= Random.Range(15, 26);
        //15% = 15, 25% = 25

        playerHydration -= Random.Range(15, 26);
        //15% = 15, 25% = 25
        */

        if (PlayerPrefs.GetInt("difficulty") == 1)
        {
            playerProtein -= Random.Range(6, 13);
            //10% = 6, 20% = 12

            playerCarbohydrates -= Random.Range(45, 90);
            //10% = 45, 20% = 90

            playerFat -= Random.Range(10, 21);
            //10% = 10, 20% = 20

            playerHydration -= Random.Range(10, 21);
            //10% = 10, 20% = 20
        }

        if (PlayerPrefs.GetInt("difficulty") == 2)
        {
            playerProtein -= Random.Range(9, 16);
            //15% = 9, 25% = 15

            playerCarbohydrates -= Random.Range(68, 114);
            //15% = 68, 25% = 113

            playerFat -= Random.Range(15, 26);
            //15% = 15, 25% = 25

            playerHydration -= Random.Range(15, 26);
            //15% = 15, 25% = 25
        }

        if (PlayerPrefs.GetInt("difficulty") == 3)
        {
            playerProtein -= Random.Range(12, 19);
            //20% = 12, 30% = 18

            playerCarbohydrates -= Random.Range(90, 136);
            //20% = 90, 30% = 135

            playerFat -= Random.Range(20, 31);
            //20% = 20, 30% = 30

            playerHydration -= Random.Range(20, 31);
            //20% = 20, 30% = 30
        }

        if (PlayerPrefs.GetInt("difficulty") == 4)
        {
            playerProtein -= Random.Range(15, 22);
            //25% = 15, 35% = 21

            playerCarbohydrates -= Random.Range(113, 159);
            //25% = 113, 35% = 158

            playerFat -= Random.Range(25, 36);
            //25% = 25, 35% = 35

            playerHydration -= Random.Range(25, 36);
            //25% = 25, 35% = 35
        }

        money = 500;

        if (playerProtein < 0 || playerCarbohydrates < 0 || playerFat < 0 || playerHydration < 0)
        {
            SceneManager.LoadScene(1);
        }else if (day >= 8)
        {
            SceneManager.LoadScene(2);
        }
    }
}
