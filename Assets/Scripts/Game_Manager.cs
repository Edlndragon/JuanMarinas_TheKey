using UnityEngine;
using UnityEngine.UI;


public class Game_Manager : MonoBehaviour
{
    public int coinsCollected;

    public GameObject coinsCounter;

public void CollectecCoint()
    {
        coinsCounter.transform.GetChild(coinsCollected).GetComponent<Image>().color = Color.white;
        coinsCollected++;
    }
}
