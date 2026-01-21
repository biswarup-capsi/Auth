using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string clientId;

    public bool isSignedIn;
    public bool signUp = true;

    //private Auth app;
    private AuthController app;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        //app = new(googleIdToken);
        app = new(clientId);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void OnGoogleClick()
    {
        //app.SignIn();
        app.Login();
    }

    public void OnAuthSwitchReq() => signUp = !signUp;
}
