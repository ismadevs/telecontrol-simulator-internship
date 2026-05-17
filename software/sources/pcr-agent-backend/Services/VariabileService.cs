using pcr_agent_backend.DTOs;
using pcr_agent_backend.Models;
using pcr_agent_backend.Services.Interfaces;
using pcr_agent_backend.Data; 
using Microsoft.EntityFrameworkCore; 

namespace pcr_agent_backend.Services;

public class VariabileService : IVariabileService 
{
    private readonly AppDbContext _context;

    // Iniezione del Database!
    public VariabileService(AppDbContext context)
    {
        _context = context;
    }

    // --- LA NUOVA GET PER IL TEMPLATE ---
    public IEnumerable<VariabileDto> GetByDeviceType(string deviceType)
    {
        // Cerchiamo tutte le variabili che hanno quel esatto DeviceType (es. "Slot")
        return _context.Variabili
            .Where(v => v.DeviceType == deviceType)
            .Select(v => new VariabileDto 
            {
                Id = v.Id,
                KName = v.KName,
                KDescription = v.KDescription,
                Level = v.Level,
                Type = v.Type,
                DeviceType = v.DeviceType
            })
            .ToList();
    }

    // NUOVO METODO ADD (POST)
    public VariabileDto? Add(CreaVariabileDto dto, out string errore)
    {
        errore = string.Empty;

        // 1. Validazione: Il nome non può essere vuoto
        if (string.IsNullOrWhiteSpace(dto.KName))
        {
            errore = "Il nome della variabile è obbligatorio.";
            return null;
        }

        // 2. Prepariamo l'oggetto per il Database
        var nuovaVariabile = new pcr_agent_backend.Models.Variabile
        {
            KName = dto.KName,
            KDescription = dto.KDescription,
            Level = dto.Level,
            Type = dto.Type,
            DeviceType = dto.DeviceType
        };

        try
        {
            // 3. Salviamo nel DB
            _context.Variabili.Add(nuovaVariabile);
            _context.SaveChanges();

            // 4. Restituiamo la variabile appena creata (con il suo nuovo ID generato dal DB)
            return new VariabileDto 
            {
                Id = nuovaVariabile.Id,
                KName = nuovaVariabile.KName,
                Level = nuovaVariabile.Level,
                Type = nuovaVariabile.Type,
                DeviceType = nuovaVariabile.DeviceType
            };
        }
        catch (Exception ex)
        {
            // Peschiamo il VERO errore nascosto nel database (l'InnerException)
            string veroErrore = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            
            // Lo stampiamo bello in rosso nel terminale per sicurezza
            Console.WriteLine($"\n[ERRORE CRITICO DB]: {veroErrore}\n"); 
            
            // Lo passiamo al frontend!
            errore = $"Errore DB: {veroErrore}";
            return null;
        }
    }

    // Metodo DELETE 
    public bool Delete(int id)
    {
        // 1. Cerchiamo la variabile nel DB
        var variabile = _context.Variabili.Find(id);

        // 2. Se non esiste, restituiamo false
        if (variabile == null) return false;

        try
        {
            // 3. La rimuoviamo e salviamo i cambiamenti
            _context.Variabili.Remove(variabile);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERRORE DELETE DB]: {ex.Message}");
            return false;
        }
    }
}