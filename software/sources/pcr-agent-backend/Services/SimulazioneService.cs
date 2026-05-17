using System.Net; // Per gestione status code HTTP
using System.Net.Http.Headers; // Per header Authorization
using System.Net.Http.Json; // Per PostAsJsonAsync
using System.Text.Json; // Per parsing JSON
using System.Collections.Concurrent;
using pcr_agent_backend.DTOs; 
using pcr_agent_backend.Services.Interfaces; 

namespace pcr_agent_backend.Services; 

// Servizio di simulazione dati verso API esterna
public class SimulazioneService : ISimulazioneService
{
    // ============================
    // CONFIG HARDCODED (solo test)
    // ============================

    private const string BaseUrl = "https://pcr-test.mexage.net"; // URL API esterna
    private const string PatName = "YOUR_AGENT"; // Identificativo client
    private const string ClientSecret = "YOUR_CLIENT_SECRET"; // Secret autenticazione

    // ============================
    // STATO SIMULAZIONI
    // ============================

    // Dizionario: ApparatoId → Token per fermare singola simulazione
    private readonly ConcurrentDictionary<int, CancellationTokenSource> _simulazioniAttive = new();

    // Cache token JWT
    private string? _accessToken; // Token attuale
    private DateTime _tokenScadenza; // Scadenza stimata

    // ============================
    // AVVIO SIMULAZIONE
    // ============================
    public bool AvviaSimulazione(StartSimulazioneDto request, out string errore)
    {
        errore = string.Empty; // Reset errore

        // Validazione: devono esserci variabili
        if (request.Variabili == null || !request.Variabili.Any())
        {
            errore = "Nessuna variabile selezionata.";
            return false;
        }

        // Evitiamo doppia simulazione sullo stesso apparato
        if (_simulazioniAttive.ContainsKey(request.ApparatoId))
        {
            errore = "Simulazione già attiva per questo apparato.";
            return false;
        }

        // Creiamo nuovo token di cancellazione
        var cts = new CancellationTokenSource();

        // Registriamo simulazione attiva
        _simulazioniAttive[request.ApparatoId] = cts;

        // Avvio ciclo in background (thread pool)
        Task.Run(() => EseguiCicloSimulazione(request, cts.Token));

        return true; // OK
    }

    // ============================
    // STOP SIMULAZIONE SINGOLO APPARATO
    // ============================
    public bool FermaSimulazione(int apparatoId)
    {
        if (!_simulazioniAttive.TryRemove(apparatoId, out var cts))
        {
            Console.WriteLine($"[SISTEMA] Nessuna simulazione attiva per apparato {apparatoId}.");
            return false;
        }

        try
        {
            cts.Cancel();
        }
        finally
        {
            cts.Dispose();
        }

        Console.WriteLine($"[SISTEMA] Simulazione apparato {apparatoId} fermata.");
        return true;
    }

    // ============================
    // TOKEN MANAGEMENT
    // ============================
    private async Task<string?> GetValidTokenAsync(HttpClient client)
    {
        // Se token valido → riutilizzo
        if (!string.IsNullOrEmpty(_accessToken) && _tokenScadenza > DateTime.UtcNow)
            return _accessToken;

        try
        {
            // Corpo richiesta login
            var body = new { secret = ClientSecret };

            // Chiamata POST autenticazione
            var response = await client.PostAsJsonAsync($"/api/v2/Pat/jwt/{PatName}", body);

            // Se fallisce → return null
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"[AUTH] Errore login: {response.StatusCode}");
                return null;
            }

            // Parsing JSON
            var content = await response.Content.ReadFromJsonAsync<JsonElement>();

            // Estrazione token
            var token = content.GetProperty("access_token").GetString();

            // Salvataggio cache
            _accessToken = token;

            // Scadenza fittizia (non fornita dall'API)
            _tokenScadenza = DateTime.UtcNow.AddMinutes(50);

            return token;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AUTH] Eccezione: {ex.Message}");
            return null;
        }
    }

    // ============================
    // RETRY HTTP
    // ============================
    private async Task<HttpResponseMessage?> PostWithRetryAsync(
        HttpClient client,
        string url,
        object payload,
        CancellationToken token,
        JsonSerializerOptions jsonOptions,
        int maxRetry = 3)
    {
        // NUOVO LOG: Serializziamo il payload e lo stampiamo a video
        string jsonInUscita = JsonSerializer.Serialize(payload, jsonOptions);
        Console.WriteLine($"\n[SIM OUTBOUND] URL: {url}");
        Console.WriteLine($"[SIM OUTBOUND] PAYLOAD:\n{jsonInUscita}\n");

        for (int i = 0; i < maxRetry; i++)
        {
            try
            {
                var response = await client.PostAsJsonAsync(url, payload, jsonOptions, token); 

                // Successo (200-299)
                if (response.IsSuccessStatusCode) return response;

                // Errori Client -> non riprovo
                if ((int)response.StatusCode >= 400 && (int)response.StatusCode < 500) return response;

                // Errori Server -> retry
                await Task.Delay(1000 * (i + 1), token);
            }
            catch
            {
                // Retry su errori rete
                await Task.Delay(1000 * (i + 1), token);
            }
        }

        return null; // fallimento
    }

    // ============================
    // CICLO PRINCIPALE
    // ============================
    private async Task EseguiCicloSimulazione(StartSimulazioneDto request, CancellationToken token)
    {
        // HttpClient locale
        using var client = new HttpClient();
        client.BaseAddress = new Uri(BaseUrl);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Separazione variabili
        var l2 = request.Variabili.Where(v => v.Level == "2").ToList();
        var l3 = request.Variabili.Where(v => v.Level == "3").ToList();

        // Intervallo simulazione globale
        int intervallo = request.IntervalloSecondi;

        int statoOnda = 1; // stato onda quadra
        var rnd = new Random(); // random generator

        // Verifichiamo se serve il ciclo continuo
        bool isContinuo = request.Variabili.Any(v => v.InviaRipetutamente || v.OndaQuadra);
        
        // --- NUOVO: FLAG PER IL PRIMO GIRO ---
        bool primoGiro = true; 

        Console.WriteLine($"[SIM] Avvio simulazione apparato {request.ApparatoId}");

        try
        {
            while (!token.IsCancellationRequested)
            {
                // Otteniamo token valido
                var jwt = await GetValidTokenAsync(client);

                if (string.IsNullOrEmpty(jwt))
                {
                    Console.WriteLine("[AUTH] Token non disponibile");
                    await Task.Delay(2000, token);
                    continue;
                }

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
                string timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                // --- FILTRAGGIO INTELLIGENTE ---
                var l2DaInviare = l2.Where(v => primoGiro || v.InviaRipetutamente || v.OndaQuadra).ToList();
                var l3DaInviare = l3.Where(v => primoGiro || v.InviaRipetutamente).ToList();

                // ===== LIVELLO 2 =====
                if (l2DaInviare.Any())
                {
                    var payload = new RawDataLevel2Request
                    {
                        Device = request.ApparatoId,
                        Mode = 0,
                        Timestamp = timestamp,
                        Variables = l2DaInviare.Select(v => new VariableLevel2
                        {
                            Object = v.VariabileId,
                            Description = v.KDescription,
                            Severity = v.Severity,
                            Value = v.OndaQuadra ? statoOnda : (int)v.Valore
                        }).ToList()
                    };

                    var res = await PostWithRetryAsync(client, "/api/v2/RawData/level2", payload, token, jsonOptions);
                    Console.WriteLine($"[SIM L2] Status: {res?.StatusCode}");
                }

                // ===== LIVELLO 3 =====
                if (l3DaInviare.Any())
                {
                    var payload = new RawDataLevel3Request
                    {
                        Device = request.ApparatoId,
                        Mode = 0,
                        Timestamp = timestamp,
                        Variables = l3DaInviare.Select(v => new VariableLevel3
                        {
                            Object = v.VariabileId,
                            Description = v.KDescription,
                            Severity = v.Severity,
                            Value = v.UsaRandom
                                ? Math.Round(rnd.NextDouble() * (v.ValoreMax - v.ValoreMin) + v.ValoreMin, 2)
                                : v.Valore
                        }).ToList()
                    };

                    var res = await PostWithRetryAsync(client, "/api/v2/RawData/level3", payload, token, jsonOptions);
                    Console.WriteLine($"[SIM L3] Status: {res?.StatusCode}");
                }

                // Toggle onda quadra
                statoOnda = statoOnda == 1 ? 0 : 1;
                
                // Spegniamo primo giro
                primoGiro = false;

                if (!isContinuo)
                {
                    Console.WriteLine($"[SIM] Invio singolo completato per apparato {request.ApparatoId}");
                    break; 
                }

                // Attesa ciclo
                await Task.Delay(intervallo * 1000, token);
            }
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine($"[SIM] Simulazione cancellata per apparato {request.ApparatoId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SIM] Errore: {ex.Message}");
        }
        finally
        {
            // Pulizia stato
            _simulazioniAttive.TryRemove(request.ApparatoId, out _);
        }
    }
}