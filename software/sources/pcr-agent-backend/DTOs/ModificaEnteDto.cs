namespace pcr_agent_backend.DTOs;

public class ModificaEnteDto
{
    // Il nuovo nome che l'operatore vuole dare all'ente
    public string Nome { get; set; } = string.Empty;

    // Il Template Device che l'utente ha scelto dalla tendina
    public string TemplateName { get; set; } = string.Empty;
}