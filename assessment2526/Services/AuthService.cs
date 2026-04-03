using Firebase.Auth;
using Firebase.Auth.Providers;

namespace assessment2526.Services;

public class AuthService
{
    // 1. Credentials
    private const string FirebaseApiKey = "AIzaSyB1U0Ap_aVl0vz-ukOCRHoc9lePwLUACjU";
    private const string FirebaseAuthDomain = "hiking-app-91304.firebaseapp.com";

    private readonly FirebaseAuthClient _client;

    // 2. Constructor (The Setup)
    public AuthService()
    {
        var config = new FirebaseAuthConfig
        {
            ApiKey = FirebaseApiKey,
            AuthDomain = FirebaseAuthDomain,
            Providers = new FirebaseAuthProvider[]
            {
                new EmailPasswordAuthProvider()
            }
        };

        _client = new FirebaseAuthClient(config);
    }

    // 3. SignUp Logic
    public async Task<User> SignUpWithEmailAsync(string email, string password, string displayName)
    {
        try
        {
            var userCredential = await _client.CreateUserWithEmailAndPasswordAsync(email, password, displayName);
            return userCredential.User;
        }
        catch (Exception ex)
        {
            throw new Exception($"Registration failed: {ex.Message}");
        }
    }

    // 4. Login Logic
    public async Task<User> LoginWithEmailAsync(string email, string password)
    {
        try
        {
            var userCredential = await _client.SignInWithEmailAndPasswordAsync(email, password);
            return userCredential.User;
        }
        catch (Exception ex)
        {
            throw new Exception($"Login failed: {ex.Message}");
        }
    }
}