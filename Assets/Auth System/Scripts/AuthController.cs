using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;

public class AuthController
{
    public event Action<FirebaseUser> OnSignedIn;
    public event Action OnSignedOut;
    public event Action<string> OnAuthError;

    private FirebaseAuth auth;
    private FirebaseUser user;

    public AuthController()
    {
        Initialize();
    }

    void Initialize()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result != DependencyStatus.Available)
            {
                OnAuthError?.Invoke("Firebase dependencies not available");
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            auth.StateChanged += HandleAuthStateChanged;
        });
    }

    void HandleAuthStateChanged(object sender, EventArgs e)
    {
        FirebaseUser newUser = auth.CurrentUser;

        if (newUser == null)
        {
            user = null;
            OnSignedOut?.Invoke();
            return;
        }

        if (newUser == user) return;

        user = newUser;
        OnSignedIn?.Invoke(user);
    }

    void ValidateField(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value)) Debug.LogError($"{fieldName} is required.");
    }

    public async void SignUpWithEmail(string email, string password, string confirmPassword)
    {
        try
        {
            ValidateField(email, "Email");
            ValidateField(password, "Password");
            ValidateField(confirmPassword, "Confirm Password");

            if (password != confirmPassword)
                throw new InvalidOperationException("Passwords do not match");

            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            user = result.User;
            OnSignedIn?.Invoke(user);
        }
        catch (Exception e)
        {
            OnAuthError?.Invoke(e.Message);
        }
    }

    public async void SignInWithEmail(string email, string password)
    {
        try
        {
            ValidateField(email, "Email");
            ValidateField(password, "Password");

            await auth.SignInWithEmailAndPasswordAsync(email, password);
        }
        catch (Exception e)
        {
            OnAuthError?.Invoke(e.Message);
        }
    }

    public async void SignInWithGoogle()
    {
        try
        {
            var provider = new FederatedOAuthProvider(
                new FederatedOAuthProviderData
                {
                    ProviderId = "google.com",
                    Scopes = new List<string> { "email", "profile" }
                });

            await auth.SignInWithProviderAsync(provider);
        }
        catch (Exception e)
        {
            OnAuthError?.Invoke(e.Message);
        }
    }

    public void SignOut() => auth?.SignOut();
}
