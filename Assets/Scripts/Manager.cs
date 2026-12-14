using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public static Manager Instance;
    private Keyboard keyboard = Keyboard.current;

    void Update()
    {
        ChangeScene();
    }

    void ChangeScene()
    {
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Main");
        }
    }
}
