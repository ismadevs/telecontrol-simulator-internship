namespace pcr_agent_backend.DTOs;

/// Spedito dal Backend al Frontend per popolare la tendina dei modelli disponibili.
/// Quando l'utente vuole aggiungere un ente e deve scegliere <include file='TemplateDevice dell'ente 
public class TemplateDeviceDto
{
    public int Id { get; set; }
    
    // Il nome da far leggere all'utente (es. "Gateway", "Slot")
    public string Name { get; set; } = string.Empty; 
}