using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using pcr_agent_backend.Data;
using pcr_agent_backend.DTOs;
using pcr_agent_backend.Models;
using pcr_agent_backend.Services.Interfaces;

namespace pcr_agent_backend.Services;

public class SyncService : ISyncService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _dbContext;

    private const string BaseUrl = "https://pcr-test.mexage.net";
    private const string PatName = "YOUR_AGENT";
    private const string ClientSecret = "YOUR_CLIENT_SECRET";

    public SyncService(HttpClient httpClient, AppDbContext dbContext)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
    }

    public async Task<string> EseguiSincronizzazioneAsync()
    {
        // 1. Login
        string token = await GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token)) return "Errore: Access Token non ricevuto.";

        // 2. Fetch e Sync (diff): INFRASTRUTTURA
        var datiInfra = await FetchInfrastructureDataAsync(token);
        var infraStats = await SyncInfrastructureAsync(datiInfra);

        // 3. Fetch e Sync (diff): TEMPLATE DEVICES
        var datiTemplates = await FetchTemplatesAsync(token);
        var templateStats = await SyncTemplatesAsync(datiTemplates);

        // 4. Fetch e Sync (diff): VARIABILI
        var datiVariabili = await FetchVariabiliAsync(token);
        var variabiliStats = await SyncVariabiliAsync(datiVariabili);

        return "Sincronizzazione completata! "
            + $"Infrastruttura [+{infraStats.added} ~{infraStats.updated} -{infraStats.deleted}], "
            + $"Template [+{templateStats.added} ~{templateStats.updated} -{templateStats.deleted}], "
            + $"Variabili [+{variabiliStats.added} ~{variabiliStats.updated} -{variabiliStats.deleted}].";
    }

    // --- AUTENTICAZIONE ---
    private async Task<string> GetAccessTokenAsync()
    {
        var url = $"{BaseUrl}/api/v2/Pat/jwt/{PatName}";
        var body = new { secret = ClientSecret };
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content);
        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var tokenDto = JsonSerializer.Deserialize<LoginResponseDto>(jsonResponse);
            return tokenDto?.AccessToken ?? string.Empty;
        }
        return string.Empty;
    }

    // --- INFRASTRUTTURA ---
    private async Task<List<Infrastruttura>> FetchInfrastructureDataAsync(string token)
    {
        var url = $"{BaseUrl}/api/v2/Infrastructure";
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var dataDto = JsonSerializer.Deserialize<InfrastrutturaEsternaDto>(jsonResponse, options);
            return dataDto?.InfrastructureOut ?? new List<Infrastruttura>();
        }
        return new List<Infrastruttura>();
    }

    // Sync incrementale: confronta i record in DB con quelli ricevuti dall'API esterna
    // e applica solo le differenze (add/update/delete) invece di un wipe-and-replace.
    private async Task<(int added, int updated, int deleted)> SyncInfrastructureAsync(List<Infrastruttura> incoming)
    {
        var existing = await _dbContext.Infrastruttura.ToDictionaryAsync(x => x.Id);
        var incomingIds = new HashSet<int>(incoming.Select(x => x.Id));
        int added = 0, updated = 0, deleted = 0;

        // DELETE: presenti in DB ma non più nell'API esterna
        foreach (var (id, row) in existing)
        {
            if (!incomingIds.Contains(id))
            {
                _dbContext.Infrastruttura.Remove(row);
                deleted++;
            }
        }

        // ADD / UPDATE
        foreach (var inc in incoming)
        {
            if (existing.TryGetValue(inc.Id, out var current))
            {
                bool changed = current.Name != inc.Name
                    || current.Type != inc.Type
                    || current.Parent != inc.Parent
                    || current.ParentId != inc.ParentId;

                if (changed)
                {
                    current.Name = inc.Name;
                    current.Type = inc.Type;
                    current.Parent = inc.Parent;
                    current.ParentId = inc.ParentId;
                    updated++;
                }
            }
            else
            {
                _dbContext.Infrastruttura.Add(inc);
                added++;
            }
        }

        await _dbContext.SaveChangesAsync();
        return (added, updated, deleted);
    }

    // --- TEMPLATE DEVICES ---
    private async Task<List<TemplateDevice>> FetchTemplatesAsync(string token)
    {
        var url = $"{BaseUrl}/api/v2/TemplateDevice";
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            
            var dtoList = JsonSerializer.Deserialize<List<TemplateDeviceSyncDto>>(jsonResponse, options);

            return dtoList?.Select(dto => new TemplateDevice
            {
                Id = dto.Id,
                Name = dto.Name
            }).ToList() ?? new List<TemplateDevice>();
        }
        return new List<TemplateDevice>();
    }

    private async Task<(int added, int updated, int deleted)> SyncTemplatesAsync(List<TemplateDevice> incoming)
    {
        var existing = await _dbContext.TemplateDevices.ToDictionaryAsync(x => x.Id);
        var incomingIds = new HashSet<int>(incoming.Select(x => x.Id));
        int added = 0, updated = 0, deleted = 0;

        foreach (var (id, row) in existing)
        {
            if (!incomingIds.Contains(id))
            {
                _dbContext.TemplateDevices.Remove(row);
                deleted++;
            }
        }

        foreach (var inc in incoming)
        {
            if (existing.TryGetValue(inc.Id, out var current))
            {
                if (current.Name != inc.Name)
                {
                    current.Name = inc.Name;
                    updated++;
                }
            }
            else
            {
                _dbContext.TemplateDevices.Add(inc);
                added++;
            }
        }

        await _dbContext.SaveChangesAsync();
        return (added, updated, deleted);
    }

    // --- VARIABILI ---
    private async Task<List<Variabile>> FetchVariabiliAsync(string token)
    {
        var url = $"{BaseUrl}/api/v2/Variable";
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            
            var dtoList = JsonSerializer.Deserialize<List<VariabileSyncDto>>(jsonResponse, options);

            return dtoList?.Select(dto => new Variabile
            {
                Id = dto.Id,
                DeviceType = dto.DeviceType,
                KName = dto.KName,  
                // Aggiunta descrizione:
                KDescription = dto.KDescription,
                Level = dto.Level,
                Type = dto.Type
            }).ToList() ?? new List<Variabile>();
        }
        return new List<Variabile>();
    }

    // NOTA: Variabile.Valore è stato locale (impostato dalla simulazione)
    // e NON arriva dall'API esterna — non va mai sovrascritto in update.
    private async Task<(int added, int updated, int deleted)> SyncVariabiliAsync(List<Variabile> incoming)
    {
        var existing = await _dbContext.Variabili.ToDictionaryAsync(x => x.Id);
        var incomingIds = new HashSet<int>(incoming.Select(x => x.Id));
        int added = 0, updated = 0, deleted = 0;

        foreach (var (id, row) in existing)
        {
            if (!incomingIds.Contains(id))
            {
                _dbContext.Variabili.Remove(row);
                deleted++;
            }
        }

        foreach (var inc in incoming)
        {
            if (existing.TryGetValue(inc.Id, out var current))
            {
                bool changed = current.DeviceType != inc.DeviceType
                    || current.KName != inc.KName
                    || current.KDescription != inc.KDescription
                    || current.Level != inc.Level
                    || current.Type != inc.Type;

                if (changed)
                {
                    current.DeviceType = inc.DeviceType;
                    current.KName = inc.KName;
                    current.KDescription = inc.KDescription;
                    current.Level = inc.Level;
                    current.Type = inc.Type;
                    updated++;
                }
            }
            else
            {
                _dbContext.Variabili.Add(inc);
                added++;
            }
        }

        await _dbContext.SaveChangesAsync();
        return (added, updated, deleted);
    }
}