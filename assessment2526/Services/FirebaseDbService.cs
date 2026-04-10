using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Storage;
using assessment2526.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace assessment2526.Services;

public class FirebaseDbService
{
    private readonly string _baseUrl = "https://hiking-app-91304-default-rtdb.europe-west1.firebasedatabase.app/";

    private readonly string _storageBucket = "hiking-app-91304.appspot.com";

    private readonly FirebaseClient _client;

    public FirebaseDbService()
    {
        _client = new FirebaseClient(_baseUrl);
    }

    public async Task<string> UploadPhotoAsync(string localPath)
    {
        try
        {
            using var stream = File.OpenRead(localPath);
            var fileName = Path.GetFileName(localPath);

            var task = new FirebaseStorage(_storageBucket)
                .Child("TrailPhotos")
                .Child(fileName)
                .PutAsync(stream);

            // Wait for upload and return the permanent URL
            string downloadUrl = await task;
            return downloadUrl;
        }
        catch (Exception)
        {
            return string.Empty;
        }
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
    public async Task SavePhotoRecordAsync(TrailPhoto photo, string userId)
    {
        await _client
            .Child("UserPhotos")
            .Child(userId)
            .PostAsync(photo);
    }
    public async Task<bool> DeletePhotoAsync(TrailPhoto photo, string userId)
    {
        try
        {
            var records = await _client
                .Child("UserPhotos")
                .Child(userId)
                .OnceAsync<TrailPhoto>();

            var recordToDelete = records.FirstOrDefault(r => r.Object.FirebaseUrl == photo.FirebaseUrl);

            if (recordToDelete != null)
            {
                await _client
                    .Child("UserPhotos")
                    .Child(userId)
                    .Child(recordToDelete.Key)
                    .DeleteAsync();

                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }
}