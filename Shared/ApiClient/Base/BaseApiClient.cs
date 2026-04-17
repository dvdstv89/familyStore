using Shared.Exceptions;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Shared.ApiClient.Base
{
    public abstract class BaseApiClient
    {
        protected readonly HttpClient _httpClient;
        protected readonly JsonSerializerOptions _jsonOptions;

        protected BaseApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        protected async Task<T?> GetAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);
            await EnsureSuccessStatusCode(response);
            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOptions);
            return apiResponse != null ? apiResponse.Data : default;
        }

        protected async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(endpoint, content);
            await EnsureSuccessStatusCode(response);
            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>(_jsonOptions);
            return apiResponse != null ? apiResponse.Data : default;
        }

        protected async Task PutAsync<TRequest>(string endpoint, TRequest data)
        {
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(endpoint, content);
            await EnsureSuccessStatusCode(response);
        }

        protected async Task DeleteAsync(string endpoint)
        {
            var response = await _httpClient.DeleteAsync(endpoint);
            await EnsureSuccessStatusCode(response);
        }

        private static async Task EnsureSuccessStatusCode(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            string errorMessage;
            List<string> errors = new();

            try
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
                if (errorResponse != null)
                {
                    errorMessage = errorResponse.Message ?? "Error en la solicitud";
                    errors = errorResponse.Errors ?? new List<string>();
                }
                else
                {
                    errorMessage = await response.Content.ReadAsStringAsync();
                }
            }
            catch
            {
                errorMessage = await response.Content.ReadAsStringAsync();
            }

            throw new ApiException((int)response.StatusCode, errorMessage, errors, response.ReasonPhrase);
        }
    }
}
