using System.Net.Http.Json;

class Program
{
    record MyObject(int Id, string Name);

    static async Task Main()
    {
        var baseUrl = "https://api.restful-api.dev/objects";
        using var client = new HttpClient();

        // Create a new object
        var createResponse = await client.PostAsJsonAsync(baseUrl, new { Name = "Original Name" });
        createResponse.EnsureSuccessStatusCode();

        var createdObject = await createResponse.Content.ReadFromJsonAsync<MyObject>();
        int objectId = createdObject.Id;
        Console.WriteLine($"Created object with ID: {objectId}");

        // Update the object
        var updateResponse = await client.PutAsJsonAsync($"{baseUrl}/{objectId}", new { Name = "Updated Name" });
        updateResponse.EnsureSuccessStatusCode();
        Console.WriteLine($"Updated object ID {objectId}");

        // Delete the object
        var deleteResponse = await client.DeleteAsync($"{baseUrl}/{objectId}");
        deleteResponse.EnsureSuccessStatusCode();
        Console.WriteLine($"Deleted object ID {objectId}");
    }
}