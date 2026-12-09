using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Tempus.Api.Tests.Infrastruktur;

// Eine angemeldete Person: eigener HttpClient mit eigenem Sitzungs-Cookie.
public sealed class TempusClient : IDisposable
{
    readonly HttpClient http;
    public string Login { get; }

    TempusClient(HttpClient http, string login) { this.http = http; Login = login; }

    public static HttpClient NeuerHttpClient(string baseUrl)
    {
        var handler = new HttpClientHandler { CookieContainer = new CookieContainer(), UseCookies = true };
        var http = new HttpClient(handler) { BaseAddress = new Uri(baseUrl + "/"), Timeout = TimeSpan.FromSeconds(60) };
        var user = Einstellungen.Wert("TEMPUS_BASIC_USER");
        var pass = Einstellungen.Wert("TEMPUS_BASIC_PASSWORD");
        if (user != null && pass != null)
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{pass}")));
        // Pflicht für alle schreibenden Aufrufe (Q02)
        http.DefaultRequestHeaders.Add("X-Tempus", "1");
        return http;
    }

    public static async Task<HttpResponseMessage> LoginVersuchAsync(HttpClient http, string login, string passwort)
        => await http.PostAsJsonAsync("api/login", new { login, password = passwort });

    public static async Task<TempusClient> AnmeldenAsync(string baseUrl, string login, string passwort)
    {
        var http = NeuerHttpClient(baseUrl);
        var antwort = await LoginVersuchAsync(http, login, passwort);
        if (antwort.StatusCode != HttpStatusCode.NoContent)
        {
            http.Dispose();
            throw new InvalidOperationException($"Anmeldung {login} fehlgeschlagen: {(int)antwort.StatusCode} {await Fehler(antwort)}");
        }
        return new TempusClient(http, login);
    }

    public Task<HttpResponseMessage> GetAsync(string pfad) => http.GetAsync(pfad);
    public Task<HttpResponseMessage> PostAsync(string pfad, object? body = null) => http.PostAsJsonAsync(pfad, body ?? new { });
    public Task<HttpResponseMessage> PutAsync(string pfad, object body) => http.PutAsJsonAsync(pfad, body);
    public Task<HttpResponseMessage> DeleteAsync(string pfad) => http.DeleteAsync(pfad);

    // ---------- häufige Aufrufe ----------

    public async Task<JsonElement> StateAsync(string monat, int? person = null)
    {
        var pfad = $"api/state?month={monat}" + (person.HasValue ? $"&person={person}" : "");
        var antwort = await http.GetAsync(pfad);
        Assert.True(antwort.IsSuccessStatusCode, $"GET {pfad} als {Login}: {(int)antwort.StatusCode} {await Fehler(antwort)}");
        return await Json(antwort);
    }

    public Task<HttpResponseMessage> BuchenAsync(string tag, string von, string bis, int pause, int projektId, string notiz = "g04-Test")
        => PostAsync("api/entries", new { day = tag, from = von, to = bis, pause, projectId = projektId, note = notiz });

    public Task<HttpResponseMessage> AendernAsync(int id, string tag, string von, string bis, int pause, int projektId, string notiz = "g04-Test")
        => PutAsync($"api/entries/{id}", new { day = tag, from = von, to = bis, pause, projectId = projektId, note = notiz });

    public async Task<int> ProjektIdAsync(string name)
    {
        var state = await StateAsync("2026-11");
        return state.GetProperty("projects").EnumerateArray().First(p => p.GetProperty("name").GetString() == name).GetProperty("id").GetInt32();
    }

    public async Task<int> EigeneIdAsync() => (await StateAsync("2026-11")).GetProperty("actor").GetProperty("id").GetInt32();

    public static IEnumerable<JsonElement> Buchungen(JsonElement state, string tag)
        => state.GetProperty("entries").EnumerateArray().Where(e => e.GetProperty("day").GetString() == tag);

    // Entfernt Buchungen eines Tages (Testdaten aus früheren Läufen), damit der Test immer gleich startet.
    public async Task TagLeerenAsync(string tag)
    {
        var state = await StateAsync(tag[..7]);
        foreach (var e in Buchungen(state, tag).ToList())
            await DeleteAsync($"api/entries/{e.GetProperty("id").GetInt32()}");
    }

    public static async Task<JsonElement> Json(HttpResponseMessage antwort)
        => JsonDocument.Parse(await antwort.Content.ReadAsStringAsync()).RootElement.Clone();

    // Fehlermeldung aus {"error": "..."}; leerer Text, wenn keine vorhanden.
    public static async Task<string> Fehler(HttpResponseMessage antwort)
    {
        var text = await antwort.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text)) return "";
        try { return JsonDocument.Parse(text).RootElement.TryGetProperty("error", out var e) ? e.GetString() ?? "" : text; }
        catch (JsonException) { return text; }
    }

    public void Dispose() => http.Dispose();
}
