namespace pcr_agent_backend.Models;

/// Rappresenta un modello di dispositivo a catalogo (es. Gateway, Slot, VIO9).
/// Definisce le caratteristiche base che tutti gli enti di questo tipo erediteranno.
public class TemplateDevice
{
    // Cambiato da Guid a int per matchare i dati di Simone
    public int Id { get; set; } 

    // Nome del modello (es. "Gateway", "VIO9")
    public string Name { get; set; } = string.Empty;

}