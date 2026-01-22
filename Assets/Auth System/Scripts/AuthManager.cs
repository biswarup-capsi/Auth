using System;
using Firebase.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AuthManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject Popup;
    [SerializeField] private Button SignUpBtn;
    [SerializeField] private Button SignInBtn;
    [SerializeField] private Button SignOutBtn;

    public Image pic;
    public Sprite anonymousPic;
    public TextMeshProUGUI statusText;
    public SpriteRenderer isActiveDot;

    [Header("Inputs")]
    public TMP_InputField signUpEmail;
    public TMP_InputField signUpPassword;
    public TMP_InputField confirmPassword;
    public TMP_InputField signInEmail;
    public TMP_InputField signInPassword;

    [Header("Data")]
    [SerializeField] private PlayerDataSO playerDataSO;

    private AuthController auth;

    void Awake()
    {
        auth = new AuthController();

        auth.OnSignedIn += HandleSignedIn;
        auth.OnSignedOut += HandleSignedOut;
        auth.OnAuthError += HandleAuthError;

        SignUpBtn.onClick.AddListener(() => ChooseAuthType(true));
        SignInBtn.onClick.AddListener(() => ChooseAuthType(false));
        Popup.SetActive(false);
    }

    private void Start()
    {
        if (!string.IsNullOrWhiteSpace(playerDataSO.playerData.userId))
        {
            statusText.text = playerDataSO.playerData.userName;
            pic.sprite = playerDataSO.playerData.profilePics[0];
            isActiveDot.color = Color.green;
            SignOutBtn.gameObject.SetActive(true);
        }
        else
        {
            statusText.text = "Guest";
            isActiveDot.color = Color.red;
            SignOutBtn.gameObject.SetActive(false);
        }
    }

    void HandleSignedIn(FirebaseUser user)
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.Log("No internet connection.");
            return;
        }
        signUpEmail.text = "";
        signUpPassword.text = "";
        confirmPassword.text = "";

        playerDataSO.playerData.userId = user.UserId;
        playerDataSO.playerData.email = user.Email;
        playerDataSO.playerData.userName = !string.IsNullOrWhiteSpace(user.DisplayName) ? user.DisplayName : user.Email;

        isActiveDot.color = Color.green;
        statusText.text = $"Welcome, {playerDataSO.playerData.userName}";

        if (user.PhotoUrl != null) LoadProfileImage(user.PhotoUrl.ToString());
        else pic.sprite = anonymousPic;
        Popup.SetActive(false);
        SignOutBtn.gameObject.SetActive(true);
        Debug.Log($"User signed in: {playerDataSO.playerData.userName} ({user.UserId})");
    }

    void HandleSignedOut()
    {
        isActiveDot.color = Color.red;
        statusText.text = "Guest";
        pic.sprite = anonymousPic;
    }

    void HandleAuthError(string message)
    {
        Debug.Log(message);
        statusText.text = message;
    }

    private async void LoadProfileImage(string url)
    {
        UnityWebRequest req = UnityWebRequestTexture.GetTexture(url);
        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success) throw new InvalidOperationException("Couldn't load profile image.");

        Texture2D tex = DownloadHandlerTexture.GetContent(req);
        pic.sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f)
        );
    }

    // UI Button Hooks
    public void SignUpClick() =>
        auth.SignUpWithEmail(
            signUpEmail.text,
            signUpPassword.text,
            confirmPassword.text);

    public void SignInClick() =>
        auth.SignInWithEmail(
            signInEmail.text,
            signInPassword.text);

    public void ChooseAuthType(bool isSignUp)
    {
        Popup.SetActive(true);
        if (isSignUp) Popup.transform.GetChild(0).gameObject.SetActive(true);
        else Popup.transform.GetChild(1).gameObject.SetActive(true);
    }

    public void GoogleClick() => auth.SignInWithGoogle();

    public void SignOutClick()
    {
        auth.SignOut();
        playerDataSO.playerData.userId= "";
        playerDataSO.playerData.email= "";
        playerDataSO.playerData.userName= "";
        playerDataSO.playerData.profilePics.Clear();
        SignOutBtn.gameObject.SetActive(false);
    }
}
