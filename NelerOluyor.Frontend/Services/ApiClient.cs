namespace NelerOluyor.Frontend.Services;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;
using NelerOluyor.Shared.DTOs;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    public ApiClient(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    private async Task PrepareRequestAsync()
    {
        // 1. Set Accept-Language for i18n
        var lang = await _js.InvokeAsync<string>("localStorage.getItem", "preferredLang");
        if (!string.IsNullOrEmpty(lang))
        {
            _http.DefaultRequestHeaders.AcceptLanguage.Clear();
            _http.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue(lang));
        }

        // 2. Set Authorization Bearer token for Auth
        var token = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<ApiResponse<T>> GetAsync<T>(string url)
    {
        await PrepareRequestAsync();
        try
        {
            var response = await _http.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return apiResponse ?? ApiResponse<T>.Error("Unknown error", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResponse<T>.Error(ex.Message, 500);
        }
    }

    public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data)
    {
        await PrepareRequestAsync();
        try
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<TResponse>>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return apiResponse ?? ApiResponse<TResponse>.Error("Unknown error", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResponse<TResponse>.Error(ex.Message, 500);
        }
    }

    public async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data)
    {
        await PrepareRequestAsync();
        try
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _http.PutAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<TResponse>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return apiResponse ?? ApiResponse<TResponse>.Error("Unknown error", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResponse<TResponse>.Error(ex.Message, 500);
        }
    }

    public async Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string url)
    {
        await PrepareRequestAsync();
        try
        {
            var response = await _http.DeleteAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<TResponse>>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return apiResponse ?? ApiResponse<TResponse>.Error("Unknown error", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResponse<TResponse>.Error(ex.Message, 500);
        }
    }
}
