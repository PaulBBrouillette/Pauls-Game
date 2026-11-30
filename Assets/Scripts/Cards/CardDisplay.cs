using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour {
    public CardRoot cData;
    public int id;
    public static int rollingInt = 0;
    public int turnsRemaining;

    public void Initialize(CardRoot data) {
        cData = data;
        Image img = GetComponent<Image>();
        img.sprite = data.shopIcon;
        id = rollingInt;
        rollingInt++;
        turnsRemaining = data.turnDuration;
    }
}