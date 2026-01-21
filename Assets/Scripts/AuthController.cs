using Firebase.Extensions;
using Google;
using UnityEngine;
using TMPro;
using Firebase.Auth;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;

public class AuthController
{
    private string _clientId;
    private GoogleSignInConfiguration configuration;
    private FirebaseAuth auth;
    private FirebaseUser user;
    public TextMeshProUGUI Username, UserEmail;
    public GameObject LoginPanel, UserPanel;
    public Image UserProfilePic;

    private string imageUrl;
    private bool isGoogleSignInInitialized = false;

    public AuthController(string clientId)
    {
        auth = FirebaseAuth.DefaultInstance;
        _clientId = clientId;
    }

    public void Login()
    {
        if (!isGoogleSignInInitialized)
        {
            GoogleSignIn.Configuration = new GoogleSignInConfiguration
            {
                RequestIdToken = true,
                WebClientId = _clientId,
                RequestEmail = true
            };
            isGoogleSignInInitialized = true;
        }

        GoogleSignIn.DefaultInstance.SignIn().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogWarning("Google sign-in was canceled.");
                return;
            }

            if (task.IsFaulted)
            {
                Debug.LogError("Google sign-in encountered an error: " + task.Exception);
                return;
            }

            GoogleSignInUser googleUser = task.Result;

            Credential credential = GoogleAuthProvider.GetCredential(googleUser.IdToken, null);

            auth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(authTask =>
            {
                if (authTask.IsCanceled)
                {
                    Debug.LogWarning("Firebase auth was canceled.");
                    return;
                }

                if (authTask.IsFaulted)
                {
                    Debug.LogError("Firebase auth failed: " + authTask.Exception);
                    return;
                }

                user = auth.CurrentUser;

                Username.text = user.DisplayName;
                UserEmail.text = user.Email;

                LoginPanel.SetActive(false);
                UserPanel.SetActive(true);

                GameManager.Instance.StartCoroutine(LoadImage(CheckImageUrl(user.PhotoUrl?.ToString())));
            });
        });
    }

    private string CheckImageUrl(string url)
    {
        if (!string.IsNullOrEmpty(url))
        {
            return url;
        }
        return imageUrl;
    }

    IEnumerator LoadImage(string imageUri)
    {
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(imageUri);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(www);
            UserProfilePic.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            Debug.Log("Image loaded successfully.");
        }
        else
        {
            Debug.LogError("Error loading profile image: " + www.error);
        }
    }
    // User SignOut From Firebase First Then again Sign IN With Google
    public void SignOut()
    {
        GoogleSignIn.DefaultInstance.SignOut();
        LoginPanel.SetActive(true);
        UserPanel.SetActive(false);
    }
}