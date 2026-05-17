namespace pcr_agent_backend.DTOs; 
// DTO che rappresenta un "Ente" (nodo della gerarchia infrastrutturale)
// Usato per trasferire dati verso il frontend senza esporre direttamente il modello DB
public class EnteDto
{
    // Identificativo univoco dell'ente (derivato dalla tabella Infrastruttura)
    public int Id { get; set; }

    // Nome semplice dell'ente (campo leggibile, es. "dev1")
    public string Nome { get; set; } = string.Empty;

    // ID del nodo padre nella gerarchia (null se è un nodo root)
    // Serve per ricostruire la struttura ad albero lato frontend
    public int? ParentId { get; set; }

    // ID dell'apparato associato
    // Permette di collegare questo ente a un dispositivo specifico
    public int ApparatoId { get; set; }
    
    // Percorso completo dell'ente nella gerarchia
    // Esempio: "MeranoMalles\dev1"
    // Utile per visualizzazione o breadcrumb nel frontend
    public string DisplayName { get; set; } = string.Empty; 
    
    // Nome del template associato (nel DB il campo si chiama "Type")
    // Esempio: "CDS Workstations"
    // Rinominato per chiarezza lato API/FE
    public string TemplateName { get; set; } = string.Empty; 
    
    // Flag che indica se il nodo ha figli (true = nodo padre)
    // Utile per UI (es. tree view espandibile)
    public bool IsParent { get; set; }
}