using UnityEngine;
using TMPro;


public class CollectionUI : MonoBehaviour
{
    public PlayerGrab playerGrab;

    public TextMeshProUGUI carryInfoText;

    public PlayerJump playerJump;

    void Update()
    {
        carryInfoText.text = "Carrying: " + playerGrab.carriedItemName +
        "\nWeight: " + playerGrab.carriedWeight + "\nJump Force: " + playerJump.CurrentJumpForce.ToString("F1");
    }
}