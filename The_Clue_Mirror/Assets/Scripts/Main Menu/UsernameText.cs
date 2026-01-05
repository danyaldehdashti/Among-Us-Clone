using UnityEngine;
using TMPro;

public class UsernameText : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private TMP_Text userNameText;
    private void OnEnable()
    {
        userNameText.text = PlayerPrefs.GetString(Constants.USERNAME);
    }
}
