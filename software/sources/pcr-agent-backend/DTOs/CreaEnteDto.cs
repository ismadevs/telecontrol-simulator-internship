namespace pcr_agent_backend.DTOs;

public class CreaEnteDto
{
    // Nome del nuovo nodo da creare
    public string Nome { get; set; } = string.Empty;

    // A quale apparato appartiene il nuovo ente
    public int ApparatoId { get; set; }

    // Padre diretto del nuovo nodo - null se deve essere una radice
    public int? ParentId { get; set; }

    // Il Template Device che l'utente ha scelto dalla tendina
    public string TemplateName { get; set; } = string.Empty;
}