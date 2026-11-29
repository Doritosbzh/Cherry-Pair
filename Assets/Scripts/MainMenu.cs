using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadLevel(string scene)
    {
        GameStats.Reset();
        SceneManager.LoadScene(scene);
    }

    public void Quit() => Application.Quit();

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame) LoadLevel("Level1");
        else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) LoadLevel("Level2");
        else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) LoadLevel("Level3");
    }
}
