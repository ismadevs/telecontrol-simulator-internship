namespace pcr_agent_backend.DTOs;

/// DTO in entrata — rappresenta i dati che il frontend invia
/// quando l'utente compila il form per aggiungere un apparato.
/// È separato da ApparatoDto (che è in USCITA) perché i dati
/// in entrata non hanno ancora un Id — lo genera il backend.
public class CreaApparatoDto
{
    // Nome digitato dall'utente nel campo di testo
    public string Nome { get; set; } = string.Empty;

    // Tipo scelto dal menu a tendina (HMR9 / SIAP / RTB)
    // Non validato lato backend — il frontend garantisce già
    // che il valore sia uno dei tre ammessi
    public string Tipo { get; set; } = string.Empty;
}