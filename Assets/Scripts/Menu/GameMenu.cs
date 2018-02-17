using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking.NetworkSystem;

public class GameMenu : MonoBehaviour
{
    public static GameMenu Singleton { get { return singleton; } }
    private static GameMenu singleton;

    public static void SetNicknameTextField(string value)
    {
        if (singleton == null) return;
        var tf = Singleton.NicknameTextField;

        if (tf != null && tf.text != value)        
            tf.text = value;        
    }

    public Button Continue;
    public Button Exit;
    public InputField NicknameTextField;

    private void Awake()
    {
        Utils.CreateSingleton(ref singleton, this);

        Continue.onClick.AddListener(OnContinue);
        Exit.onClick.AddListener(OnExit);
        NicknameTextField.onEndEdit.AddListener(OnChangeNickname);
    }

    private void OnContinue()
    {
        Game.HideGameMenu();
    }

    private void OnExit()
    {
        if (Game.IsServer)
            NetworkManager.Singleton.StopHost();
        else
            NetworkManager.Singleton.StopClient();
    }

    private void OnChangeNickname(string value)
    {
        Game.LocalPlayer.SetNickname(value);
    }
}