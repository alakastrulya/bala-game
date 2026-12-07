using UnityEngine;
using UnityEngine.UI;

// Put on the "Costumes" button in the Main Menu. Nothing to set in the On Click list.
[RequireComponent(typeof(Button))]
public class WardrobeButton : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Wardrobe.Open);
    }
}
