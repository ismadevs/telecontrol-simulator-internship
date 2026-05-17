using pcr_agent_backend.Data; 
using pcr_agent_backend.DTOs; 
using pcr_agent_backend.Models; 
using pcr_agent_backend.Services.Interfaces; 
using Microsoft.EntityFrameworkCore; 

namespace pcr_agent_backend.Services; 

// Servizio che gestisce la logica sugli Apparati
public class ApparatoService : IApparatoService
{
    private readonly AppDbContext _context; // Riferimento al DbContext per accesso al DB

    // Costruttore con dependency injection del DbContext
    public ApparatoService(AppDbContext context)
    {
        _context = context; // Assegniamo il contesto iniettato
    }

    // Metodo per ottenere tutti gli Apparati
    public IEnumerable<ApparatoDto> GetAll(string? search = null)
    {
        // La tabella Infrastruttura rappresenta una struttura gerarchica (albero).
        // Gli elementi con ParentId == null sono i nodi radice → li consideriamo "Apparati".

        // Creiamo la query base: solo nodi root
        var query = _context.Infrastruttura.Where(i => i.ParentId == null);

        // Se l'utente ha scritto qualcosa nella barra di ricerca
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Filtriamo se il testo è contenuto nel Nome OPPURE nel Tipo
            // EF Core tradurrà questo in una query SQL con l'operatore OR
            query = query.Where(i => i.Name.Contains(search) || i.Type.Contains(search));
        }

        return query
            .Select(i => new ApparatoDto
            {
                Id = i.Id,
                Nome = i.Name,
                Tipo = i.Type
            })
            .ToList();
    }

    // Creazione nuovo apparato
    public ApparatoDto? Add(CreaApparatoDto dto, out string errore)
    {
        errore = string.Empty;

        // TEST 1: Campo vuoto o solo spazi
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            errore = "Il nome dell'apparato è obbligatorio.";
            return null;
        }

        // TEST 2: Duplicato (Stesso nome E stesso tipo)
        // Controlliamo se esiste già un apparato root con questa combinazione
        bool esisteGia = _context.Infrastruttura.Any(i =>
            i.ParentId == null &&
            i.Name.ToLower() == dto.Nome.ToLower() &&
            i.Type == dto.Tipo);

        if (esisteGia)
        {
            errore = $"Esiste già un apparato '{dto.Nome}' di tipo {dto.Tipo}.";
            return null;
        }

        // 3. Creazione dell'entità per il DB
        var nuovaEntita = new Infrastruttura
        {
            Name = dto.Nome,
            Type = dto.Tipo,
            ParentId = null // È un apparato root
        };

        try
        {
            _context.Infrastruttura.Add(nuovaEntita);
            _context.SaveChanges(); // Qui il DB genera l'ID automaticamente

            // 4. Restituiamo il DTO con l'ID appena generato
            return new ApparatoDto
            {
                Id = nuovaEntita.Id,
                Nome = nuovaEntita.Name,
                Tipo = nuovaEntita.Type
            };
        }
        catch (Exception)
        {
            errore = "Errore durante il salvataggio sul database.";
            return null;
        }
    }
}