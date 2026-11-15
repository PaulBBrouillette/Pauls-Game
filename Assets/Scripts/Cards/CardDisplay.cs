using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour {
    public CardData cardData;
    public CardTestRoot cData;
    public int id;
    public static int rollingInt = 0;
    public int turnsRemaining;

    public void Initialize(CardTestRoot data) {
        cData = data;
        Image img = GetComponent<Image>();
        img.sprite = data.shopIcon;
        id = rollingInt;
        rollingInt++;
        turnsRemaining = data.turnDuration;
    }
}