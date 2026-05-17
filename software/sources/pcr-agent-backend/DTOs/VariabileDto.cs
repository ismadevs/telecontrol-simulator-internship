namespace pcr_agent_backend.DTOs;

public class VariabileDto
{
    // 1. Corretto: Ora è un int invece di Guid
    public int Id { get; set; } 

    // 2. Corretto: Aggiunto KName per il nome della variabile (es. "Alimentazione 220V")
    public string KName { get; set; } = string.Empty; 

    // AGGIUNGO KDescription
    public string KDescription { get; set; } = string.Empty; 

    public string Level { get; set; } = string.Empty;
    
    public string Type { get; set; } = string.Empty; 

    // 3. Corretto: Aggiunto DeviceType (es. "Slot")
    public string DeviceType { get; set; } = string.Empty; 
}