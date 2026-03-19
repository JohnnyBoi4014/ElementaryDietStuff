using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BuyScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameManager gm;
    public FoodBehavior item;

    public void buyItem()
    {
        if (gm.money >= item.price)
        {
            gm.money -= item.price;
            
            gm.playerProtein += item.proteinNum;
            gm.playerCarbohydrates += item.carbNum;
            gm.playerFat += item.fatsNum;
            gm.playerHydration += item.hydrationNum;
        }
    }
}
