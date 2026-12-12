using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using examen2_JulioRomero.Models;

namespace examen2_JulioRomero.Services;

public static class ApiService
{
    static readonly HttpClient Client = new() { BaseAddress = new Uri("https://dummyjson.com/"), Timeout = TimeSpan.FromSeconds(25) };
    static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    static void Check()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet) throw new InvalidOperationException("Sin conexión a Internet.");
    }

    static async Task<T> Read<T>(HttpResponseMessage response)
    {
        if (! response.IsSuccessStatusCode) throw new InvalidOperationException($"Error del servidor ({(int)response.StatusCode}).");
        return JsonSerializer.Deserialize<T>(await response.Content.ReadAsStringAsync(), Options) ?? throw new InvalidOperationException("Respuesta vacía.");
    }

    public static async Task Login(string username, string password)
    {
        Check();
        using var response = await Client.PostAsJsonAsync("auth/login", new { username, password });
        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest || response.StatusCode == System.Net.HttpStatusCode.Unauthorized) throw new InvalidOperationException("Usuario o contraseña incorrectos.");
        var data = await Read<LoginResponse>(response);
        if (string.IsNullOrWhiteSpace(data.AccessToken)) throw new InvalidOperationException("No se recibió el token.");
        await SecureStorage.Default.SetAsync("accessToken", data.AccessToken);
    }

    public static async Task<User> Profile()
    {
        Check();
        var token = await SecureStorage.Default.GetAsync("accessToken");
        if (string.IsNullOrEmpty(token)) throw new InvalidOperationException("Inicie sesión nuevamente.");
        using var request = new HttpRequestMessage(HttpMethod.Get, "auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await Client.SendAsync(request);
        return await Read<User>(response);
    }

    public static async Task<List<User>> Users()
    {
        Check();
        using var response = await Client.GetAsync("users?limit=30");
        return(await Read<UsersResponse>(response)).Users;
    }

    public static void Logout() => SecureStorage.Default.Remove("accessToken");
}
