using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pcr_agent_backend.Models;

public class Variabile
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]    
    public int Id { get; set; }

    // QUESTO È IL COLLEGAMENTO AL TEMPLATE! Combacerà col "Name" del TemplateDevice
    public string DeviceType { get; set; } = string.Empty;

    // --- Dati di Base (Simone) ---
    public string KName { get; set; } = string.Empty;  // Il nome della variabile 
    // Aggiungo KDescription (es. "Temperatura")
    public string KDescription { get; set; } = string.Empty; 
    public string Level { get; set; } = string.Empty; // "2" (Allarme) o "3" (Misura)
    public string Type { get; set; } = string.Empty;  // "boolean", "float"
    public double? Valore { get; set; } // Valore della variabile - 0 o 1 per level 2 o valori deciamli per level 3
}