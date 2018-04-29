using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static MainMenu Singleton { get { return singleton; } }

    private static MainMenu singleton;

    public static string TextFieldValue
    {
        get;
        set;
    }

    public Button CreateButton { get; private set; }
    public Button JoinButton { get; private set; }
    public InputField IpAddrInput { get; private set; }
    public InputField PlayerNameTextField { get; private set; }

    private void Awake()
    {
        //Utils.CreateSingleton(ref singleton, this);
        singleton = this;

        InitProperties();
        
        CreateButton.onClick.AddListener(Game.CreateLobby);
        JoinButton.onClick.AddListener(JoinGame);

        TextFieldValue = PlayerNameTextField.text;
        PlayerNameTextField.onValueChanged.AddListener(x => TextFieldValue = x);
    }    

    public void JoinGame()
    {
        Game.JoinLobby(IpAddrInput.text);
    }

    private void InitProperties()
    {
        CreateButton = Utils.FindComponentByName<Button>("CreateButton");
        JoinButton = Utils.FindComponentByName<Button>("JoinButton");
        IpAddrInput= Utils.FindComponentByName<InputField>("IpAddressTextBox");
        PlayerNameTextField = Utils.FindComponentByName<InputField>("NicknameTextBox");
    }
}
