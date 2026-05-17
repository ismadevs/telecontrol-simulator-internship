namespace pcr_agent_backend.DTOs;

public class CreaVariabileDto
{
    public string KName { get; set; } = string.Empty;
    public string KDescription { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty; // es. "2" o "3"
    public string Type { get; set; } = string.Empty;  // es. "Digital", "Analog"
    
    // A quale Template appartiene questa nuova variabile?
    public string DeviceType { get; set; } = string.Empty; 
}