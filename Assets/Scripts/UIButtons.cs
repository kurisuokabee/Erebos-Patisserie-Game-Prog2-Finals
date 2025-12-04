using UnityEngine;

public class UIButtons : MonoBehaviour
{   
    public void OpenSettingsPanel()
    {   
        GameManager.Instance.PauseGame();
        Settings.instance.OpenPanel();
    }
}
