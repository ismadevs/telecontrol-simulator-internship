namespace pcr_agent_backend.DTOs;

/// Oggetto di trasferimento dati per gli Apparati.
public class ApparatoDto
{
    public int Id { get; set; } // <--- CAMBIATO DA Guid A int
    
    public string Nome { get; set; } = string.Empty;
    
    public string Tipo { get; set; } = string.Empty;

    // Proprietà extra per semplificare il rendering in React: "Root 1 (HMR9)"
    public string DisplayName => $"{Nome} ({Tipo})";

    public List<EnteDto> Enti { get; set; } = new();
}