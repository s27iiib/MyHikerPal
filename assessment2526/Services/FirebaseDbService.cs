using Firebase.Database;
using Firebase.Database.Query;
using assessment2526.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        try
        {
            var trails = await _client
                .Child("Trails")
                .OnceAsync<TrailSession>();

            return trails
                .Select(item => new TrailSession
                {
                    FirebaseKey = item.Key,

                    Id = item.Object.Id,
                    UserId = item.Object.UserId,
                    Date = item.Object.Date,
                    Steps = item.Object.Steps,
                    Time = item.Object.Time,
                    Distance = item.Object.Distance,
                    StartLocation = item.Object.StartLocation,
                    Elevation = item.Object.Elevation
                })
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ToList();
        }
        catch
        {
            return new List<TrailSession>(); 
        }
    }

    public async Task<bool> DeleteTrailAsync(string firebaseKey)
    {
        try
        {
            await _client
                .Child("Trails")
                .Child(firebaseKey)
                .DeleteAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}