using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking.NetworkSystem;

public class GameMenu : MonoBehaviour
{
    //public static GameMenu Singleton { get { return singleton; } }
    private static GameMenu singleton;

    //public static void SetNicknameTextField(string value)
    //{
    //    if (singleton == null) return;
    //    var tf = singleton.NicknameTextField;

    //    if (tf != null && tf.text != value)        
    //        tf.text = value;        
    //}

    //public static void ToggleGameMenu()
    //{
    //    Utils.ToggleActive(singleton.gameObject);
    //}

    public Button Continue;
    public Button Exit;
    public InputField NicknameTextField;

    public bool IsOpen { get { return gameObject.activeInHierarchy; } }

    public void Show()
    {
        Show(true);
    }

    public void Hide()
    {
        Show(false);
    }

    public void Toggle()
    {
        Show(!gameObject.activeSelf);
    }

    public void SetNickname(string value)
    {
        if (NicknameTextField != null && NicknameTextField.text != value)
            NicknameTextField.text = value;
    }

    private void Awake()
    {
        Continue.onClick.AddListener(OnContinue);
        Exit.onClick.AddListener(OnExit);

        NicknameTextField
            .onEndEdit.AddListener(OnChangeNickname);        
    }

    private void Start()
    {
        Player.Local.ChangeNicknameEvent += 
            x => NicknameTextField.text = x;
    }

    private void OnContinue()
    {
        Show(false);
    }

    private void OnExit()
    {
        Game.Disconnect();
    }

    private void OnChangeNickname(string value)
    {
        Game.LocalPlayer.SetNickname(value);
    }

    private void Show(bool value)
    {
        Utils.SetActive(gameObject, value);
    }
}