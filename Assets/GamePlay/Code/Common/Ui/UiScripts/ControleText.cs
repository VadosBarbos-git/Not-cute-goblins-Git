using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ControleText : MonoBehaviour
{
    public List<TextMeshProUGUI> ListText;

    public void ReadValue(int value)
    {
        foreach (var item in ListText)
        {
            item.text = value.ToString();
        }
    }
}
