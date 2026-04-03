using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Threading.Tasks;

namespace assessment2526.Services;

public class AuthService
{
    private const string FirebaseApiKey = "AIzaSyB1U0Ap_aVl0vz-ukOCRHoc9lePwLUACjU";
    private const string FirebaseAuthDomain = "hiking-app-91304.firebaseapp.com";

    private readonly FirebaseAuthClient _client;

    // 2. The Constructor: Sets up the connection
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

    // 3. Register a New Hiker
    public async Task<User> SignUpWithEmailAsync(string email, string password, string displayName)
    {
        try
        {
            // This sends the data to the Firebase Cloud
            var userCredential = await _client.CreateUserWithEmailAndPasswordAsync(email, password, displayName);
            return userCredential.User;
        }
        catch (Exception ex)
        {
            // This will show errors like "Password too short" or "Email already exists"
            throw new Exception(ex.Message);
        }
    }

    // 4. Login an Existing Hiker
    public async Task<User> LoginWithEmailAsync(string email, string password)
    {
        try
        {
            var userCredential = await _client.SignInWithEmailAndPasswordAsync(email, password);
            return userCredential.User;
        }
        catch (Exception ex)
        {
            // This will show errors like "Invalid Password"
            throw new Exception(ex.Message);
        }
    }
}