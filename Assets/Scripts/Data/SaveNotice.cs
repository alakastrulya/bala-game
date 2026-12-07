using System.Collections;
using UnityEngine;
using TMPro;

public class SaveNotice : MonoBehaviour
{
    [SerializeField] TMP_Text message;
    [SerializeField] float showTime = 4f;

    void Start()
    {
        message.gameObject.SetActive(false);
        if (SaveSystem.Data != null && SaveSystem.LoadFailed) StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        SaveSystem.AcknowledgeLoadFailed();
        Loc.Put(message, Loc.T("save_damaged"));
        message.gameObject.SetActive(true);
        yield return new WaitForSeconds(showTime);
        message.gameObject.SetActive(false);
    }
}
