using System.Text.Json;
using BlazorApp1.Models;

namespace BlazorApp1.Services;

public class ExerciseService
{
    public async Task<List<ExerciseJson>> GetExercisesAsync()
    {
        string json = await File.ReadAllTextAsync(
            "Data/exercises.json"
        );

        return JsonSerializer.Deserialize<List<ExerciseJson>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? [];
    }
}