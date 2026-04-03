using Firebase.Auth;
using Firebase.Auth.Providers;

namespace assessment2526.Services;

public class AuthService
{
    private const string FirebaseApiKey = "AIzaSyB1U0Ap_aVl0vz-ukOCRHoc9lePwLUACjU";
    private const string FirebaseAuthDomain = "hiking-app-91304.firebaseapp.com";

    private readonly FirebaseAuthClient _client;

    public AuthService()
    {
        // We create the configuration for the messenger
        var config = new FirebaseAuthConfig
        {
            ApiKey = FirebaseApiKey,
            AuthDomain = FirebaseAuthDomain,
            Providers = new FirebaseAuthProvider[]
            {
                new EmailPasswordAuthProvider()
            }
        };

        // Initialize the client
        _client = new FirebaseAuthClient(config);
    }
    // This method sends the hiker's details to the Firebase cloud
    public async Task<User> SignUpWithEmailAsync(string email, string password, string displayName)
    {
        try
        {
            // Create the user in Firebase
            var userCredential = await _client.CreateUserWithEmailAndPasswordAsync(email, password, displayName);

            // Return the user object (contains the unique ID)
            return userCredential.User;
        }
        catch (Exception ex)
        {
            // If the email is already taken or the password is too weak, this will catch it
            throw new Exception($"Registration failed: {ex.Message}");
        }
    }
}