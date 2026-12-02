using UnityEngine;
using UnityEngine.UI;

// Put on the Toggle in Settings: turns particles, flash, shake, hit stop and post-processing on or off.
[RequireComponent(typeof(Toggle))]
public class EffectsToggle : MonoBehaviour
{
    Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnChanged);
    }

    void OnEnable()
    {
        // the panel can be opened from the menu or from pause: always show the current value
        toggle.SetIsOnWithoutNotify(JuiceManager.On);
    }

    void OnChanged(bool on)
    {
        JuiceManager.SetOn(on);
        SaveSystem.Save();
    }
}
