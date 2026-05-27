using TMPro;
using UnityEngine;

public class EndingController : MonoBehaviour
{
    public TMP_Text m_Text;
    public void SetEnding(EndingType type)
    {
        m_Text.text = Localization_Mng.Instance.Get(TableType.Ending, type.ToString());
    }
}
