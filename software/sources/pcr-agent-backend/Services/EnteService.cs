using pcr_agent_backend.DTOs;
using System.Text.RegularExpressions;
using pcr_agent_backend.Models;
using pcr_agent_backend.Data;
using pcr_agent_backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
 
namespace pcr_agent_backend.Services;
 
public class EnteService : IEnteService
{
    private readonly AppDbContext _context;
 
    public EnteService(AppDbContext context)
    {
        _context = context;
    }
 
    // --- FUNZIONI HELPER PER LA GERARCHIA ---
    
    private string CalcolaPercorso(Infrastruttura ente, List<Infrastruttura> tutti, string nomeApparato)
    {
        var padre = tutti.FirstOrDefault(e => e.Id == ente.ParentId);
        if (padre != null && padre.ParentId != null) 
        {
            return $"{CalcolaPercorso(padre, tutti, nomeApparato)}\\{ente.Name}";
        }
        return $"{nomeApparato}\\{ente.Name}";
    }

    private List<Infrastruttura> TrovaTuttiIDiscendenti(int parentId, List<Infrastruttura> tutti)
    {
        var figli = tutti.Where(i => i.ParentId == parentId).ToList();
        var risultato = new List<Infrastruttura>();
        foreach (var f in figli)
        {
            risultato.Add(f);
            risultato.AddRange(TrovaTuttiIDiscendenti(f.Id, tutti));
        }
        return risultato;
    }
    
    private void RaccogliDiscendentiPerEliminazione(int parentId, List<Infrastruttura> lista)
    {
        var figli = _context.Infrastruttura.Where(i => i.ParentId == parentId).ToList();
        foreach (var figlio in figli)
        {
            lista.Add(figlio);
            RaccogliDiscendentiPerEliminazione(figlio.Id, lista);
        }
    }
    
    // --- METODI DELL'INTERFACCIA ---

    public IEnumerable<EnteDto> GetByApparatoId(int apparatoId)
    {
        var apparato = _context.Infrastruttura.Find(apparatoId);
        if (apparato == null) return Enumerable.Empty<EnteDto>();

        var tutti = _context.Infrastruttura.ToList();
        var discendenti = TrovaTuttiIDiscendenti(apparatoId, tutti);

        return discendenti.Select(e => new EnteDto
        {
            Id = e.Id,
            Nome = e.Name,
            ParentId = e.ParentId,
            ApparatoId = apparatoId,
            DisplayName = CalcolaPercorso(e, tutti, apparato.Name),
            // Mappiamo il campo 'Type' del DB nella proprietà 'TemplateName' del DTO
            TemplateName = e.Type, 
            IsParent = tutti.Any(figlio => figlio.ParentId == e.Id)
        }).ToList();
    }
 
    public EnteDto? Add(CreaEnteDto dto, out string errore)
    {
        errore = string.Empty;
 
        // 1. Validazione base del nome
        if (string.IsNullOrWhiteSpace(dto.Nome) || !Regex.IsMatch(dto.Nome, @"^[a-zA-Z0-9\s\-_]+$"))
        {
            errore = "Nome non valido. Usa solo lettere, numeri, spazi, trattini e underscore.";
            return null;
        }

        int targetParentId = dto.ParentId ?? dto.ApparatoId;

        // 2. Controllo Duplicati Migliorato
        // Cerchiamo se sotto questo specifico genitore esiste GIÀ un ente con lo STESSO NOME esatto
        bool esisteGia = _context.Infrastruttura.Any(i => 
            i.ParentId == targetParentId && 
            i.Name.ToLower() == dto.Nome.ToLower());

        if (esisteGia)
        {
            errore = $"Esiste già un ente chiamato '{dto.Nome}' a questo livello.";
            return null;
        }
 
        // 3. Creazione e salvataggio
        var nuovo = new Infrastruttura
        {
            Name = dto.Nome,
            ParentId = targetParentId,
            Type = dto.TemplateName 
        };
 
        _context.Infrastruttura.Add(nuovo);
        _context.SaveChanges();

        return new EnteDto 
        { 
            Id = nuovo.Id, 
            Nome = nuovo.Name, 
            ParentId = nuovo.ParentId, 
            ApparatoId = dto.ApparatoId,
            TemplateName = nuovo.Type 
        };
    }
   
    public EnteDto? Update(int id, ModificaEnteDto dto, out string errore)
    {
        errore = string.Empty;
 
        // 1. Carichiamo l'ente dal database
        var ente = _context.Infrastruttura.FirstOrDefault(i => i.Id == id);
        if (ente == null || ente.ParentId == null)
        {
            errore = "L'ente richiesto non è stato trovato.";
            return null;
        }
 
        // 2. Validazione sintassi
        if (string.IsNullOrWhiteSpace(dto.Nome) || !Regex.IsMatch(dto.Nome, @"^[a-zA-Z0-9\s\-_]+$"))
        {
            errore = "Nome non valido o contenente caratteri speciali.";
            return null;
        }

        // 3. Controllo Duplicati (ESCLUDENDO SE STESSI)
        // Se sto cambiando il nome, verifico che non ci sia un "fratello" con il nome che voglio usare
        bool esisteGia = _context.Infrastruttura.Any(i => 
            i.Id != id && // Escludo l'ente che sto modificando!
            i.ParentId == ente.ParentId && // Cerco tra gli enti "fratelli"
            i.Name.ToLower() == dto.Nome.ToLower());

        if (esisteGia)
        {
            errore = $"Esiste già un ente chiamato '{dto.Nome}' a questo livello.";
            return null;
        }
 
        // 4. Aggiorniamo i dati e salviamo
        ente.Name = dto.Nome.Trim();
        ente.Type = dto.TemplateName; 
 
        _context.SaveChanges();
 
        // 5. Restituiamo il DTO aggiornato
        var root = _context.Infrastruttura.Find(ente.ParentId); 
 
        return new EnteDto {
            Id = ente.Id,
            Nome = ente.Name,
            DisplayName = $"{root?.Name ?? "N/D"}\\{ente.Name}",
            ParentId = ente.ParentId,
            TemplateName = ente.Type
        };
    }
 
    public bool Delete(int id, out string errore)
    {
        errore = string.Empty;
 
        var enteDaEliminare = _context.Infrastruttura.Find(id);
        if (enteDaEliminare == null)
        {
            errore = "Ente non trovato.";
            return false;
        }
 
        var tuttiIDaEliminare = new List<Infrastruttura> { enteDaEliminare };
        RaccogliDiscendentiPerEliminazione(id, tuttiIDaEliminare);
 
        _context.Infrastruttura.RemoveRange(tuttiIDaEliminare);
        _context.SaveChanges();
 
        return true;
    }
}