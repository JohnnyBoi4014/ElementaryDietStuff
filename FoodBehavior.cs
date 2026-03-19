using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FoodBehavior : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        canv.SetActive(false);

        nameTxt.text = name;
        priceTxt.text = "¢" + price;

        //avg amt child gets to spend for lunch is [$25 a week] [$5 a day]
        //avg cost of apple: 40 cents
        //avg cost of banana: 30 cents
        //avg cost of pizza: $2
        //avg cost of chicken nuggets: $2 & 50 cents
        //avg cost of salad: 30 cents
        //avg cost of cookie: $1
        //avg cost of breadsticks: $1 & 60 cents



        //[5 days of school a week]

        //proteinNum = 1;
        //Protein over the week. Average child needs 34 grams of protein per day (170 per 5 days) (# used: 60g per week)

        //carbNum = 1;
        //Carbs over the week. Average child needs 270 grams of carbs per day (1350 per 5 days) (# used: 450g per week)

        //fatsNum = 1;
        //Fats over the week. Average child needs 60 grams of fat per day (300 per 5 days) (# used: 100g per week)

        //hydrationNum = 1;
        //Hydration over the week. Average child needs 60 ounces of water per day (300 per 5 days) (# used: 100oz per week)
    }

    // Update is called once per frame

    public GameObject canv;
    public GameObject mouseToucher;
    
    public int price;
    
    public int proteinNum = 0;
    //Apple has 1 gram
    //Banana has 1 gram
    //Chicken Nugget has 4 grams (12 for 3 nuggets)
    //Cheese Pizza has 10 grams
    //Cookie has 1 gram
    //Breadstick offers 6 grams
    //Salad has 0 grams

    public int carbNum = 0;
    //Apple has 25 grams
    //Banana has 27 grams
    //Chicken Nugget has 5 grams (15 for 3 nuggets)
    //Cheese Pizza has 35 grams
    //Cookie has 20 grams
    //Breadstick has 26 grams
    //Salad has 3 grams

    public int fatsNum = 0;
    //Apple has 1 gram
    //Banana has 0 grams
    //Chicken Nugget has 4 grams (12 for 3 nuggets)
    //Cheese Pizza has 12 grams
    //Cookie has 8 grams
    //Breadstick has 9 grams
    //Salad has 0 grams

    public int hydrationNum = 0;
    //Apple has 5 ounces
    //Banana has 3 ounces
    //Chicken Nugget has -2 ounces (-6 for 3 nuggets)
    //Cheese Pizza has -4 ounces
    //Cookie has -2 ounces
    //Breadstick has -3 ounces
    //Salad has 6 ounces

    void Update()
    {
        
    }

    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI priceTxt;
    public string name;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == mouseToucher)
        {
            canv.SetActive(true);
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == mouseToucher)
        {
            canv.SetActive(false);
        }
    }
}
