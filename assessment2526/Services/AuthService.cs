using Firebase.Auth;
using Firebase.Auth.Providers;
using Microsoft.Maui.Storage; 
using System;
using System.Threading.Tasks;

namespace assessment2526.Services;

public class AuthService
{
    private const string FirebaseApiKey = "AIzaSyB1U0Ap_aVl0vz-ukOCRHoc9lePwLUACjU";
    private const string FirebaseAuthDomain = "hiking-app-91304.firebaseapp.com";

    private readonly FirebaseAuthClient _client;
    public FirebaseAuthClient Client => _client;

   
    public string UserUID => _client?.User?.Uid ?? "Anonymous";

    public AuthService()
    {
        var config = new FirebaseAuthConfig
        {
            ApiKey = FirebaseApiKey,
            AuthDomain = FirebaseAuthDomain,
            Providers = new FirebaseAuthProvider[]
            {
                new EmailProvider()
            }
        };

        _client = new FirebaseAuthClient(config);
    }

    public async Task<User> SignUpWithEmailAsync(string email, string password, string displayName)
    {
        try
        {
            var userCredential = await _client.CreateUserWithEmailAndPasswordAsync(email, password, displayName);

            
            SaveCredentials(email, password);

            return userCredential.User;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<User> LoginWithEmailAsync(string email, string password)
    {
        try
        {
            var userCredential = await _client.SignInWithEmailAndPasswordAsync(email, password);

           
            SaveCredentials(email, password);

            return userCredential.User;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

  
    public async Task<bool> CheckAutoLogin()
    {
        string email = Preferences.Default.Get("SavedEmail", string.Empty);
        string password = Preferences.Default.Get("SavedPassword", string.Empty);

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            return false;

        try
        {
            await _client.SignInWithEmailAndPasswordAsync(email, password);
            return true;
        }
        catch
        {
            return false; 
        }
    }

    
    public void SignOut()
    {
        Preferences.Default.Remove("SavedEmail");
        Preferences.Default.Remove("SavedPassword");
        _client.SignOut();
    }

    private void SaveCredentials(string email, string password)
    {
        Preferences.Default.Set("SavedEmail", email);
        Preferences.Default.Set("SavedPassword", password);
    }
}