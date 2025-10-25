using CodingAcademy.Backend.DTOs;
using CodingAcademy.Shared.DTOs;
using System.Net.Http.Json;

namespace CodingAcademy.Shared.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "api/Trainer"; // Endpoint API Trainer

        // HttpClient diinjeksikan melalui Dependency Injection
        public TrainerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // --- READ ALL ---
        public async Task<List<TrainerDto>?> GetTrainersAsync() =>
            await _httpClient.GetFromJsonAsync<List<TrainerDto>>(BaseUrl);

        // --- READ BY ID ---
        public async Task<TrainerDto?> GetTrainerByIdAsync(int id) =>
            await _httpClient.GetFromJsonAsync<TrainerDto>($"{BaseUrl}/{id}");

        // --- CREATE (POST) ---
        public async Task<TrainerDto?> CreateTrainerAsync(TrainerCreateUpdateDto trainer)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, trainer);

            // Melemparkan pengecualian jika kode status bukan 2xx (misalnya 400 atau 500)
            response.EnsureSuccessStatusCode();

            // Mengembalikan TrainerDto yang baru dibuat, termasuk ID yang di-generate
            return await response.Content.ReadFromJsonAsync<TrainerDto>();
        }

        // --- UPDATE (PUT) ---
        public async Task UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainer)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", trainer);

            // EnsureSuccessStatusCode akan memverifikasi 204 No Content/200 OK
            response.EnsureSuccessStatusCode();
        }

        // --- DELETE ---
        public async Task DeleteTrainerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");

            // Memastikan kode status 204 No Content
            response.EnsureSuccessStatusCode();
        }
    }
}