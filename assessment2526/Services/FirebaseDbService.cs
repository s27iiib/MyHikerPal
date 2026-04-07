using Firebase.Database;
using Firebase.Database.Query;
using assessment2526.Models;

namespace assessment2526.Services;

public class FirebaseDbService
{
    private readonly string _baseUrl = "https://hiking-app-91304-default-rtdb.europe-west1.firebasedatabase.app/";
    private readonly FirebaseClient _client;

    public FirebaseDbService()
    {
        _client = new FirebaseClient(_baseUrl);
    }

    public async Task SaveTrailAsync(TrailSession session)
    {
        await _client
            .Child("Trails")
            .PostAsync(session);
    }

    public async Task<List<TrailSession>> GetUserTrailsAsync(string userId)
    {
        var trails = await _client
            .Child("Trails")
            .OnceAsync<TrailSession>();

        return trails
            .Select(item => item.Object)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToList();
    }
}