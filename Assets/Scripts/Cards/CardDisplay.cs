using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour {
    public CardRoot data;
    public int id;
    public static int rollingInt = 0;
    public int turnsRemaining;

    public void Initialize(CardRoot data) {
        this.data = data;
        Image img = GetComponent<Image>();
        img.sprite = data.shopIcon;
        id = rollingInt;
        rollingInt++;
        turnsRemaining = data.turnDuration;
    }
}