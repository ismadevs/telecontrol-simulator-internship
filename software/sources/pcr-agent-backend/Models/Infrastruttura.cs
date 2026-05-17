using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pcr_agent_backend.Models;
public class Infrastruttura
{
    // Identificativo univoco del nodo, letto direttamente dal JSON reale.
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Generazione ID
    public int Id { get; set; }

    // Il nome dell'Apparato o dell'Ente (es. "MeranoMalles_3.3.0_ACC..." o "Stations")
    public string Name { get; set; } = string.Empty;

    // Il modello o la tipologia tecnica (es. "HMR9", "CIU Couples")
    public string Type { get; set; } = string.Empty;

    // Una stringa descrittiva fornita dal JSON che fa vedere tutto il "percorso" 
    // dell'albero (utile magari per la UI in futuro, per i breadcrumb)
    public string Parent { get; set; } = string.Empty; 

    // IL MOTORE DELLA GERARCHIA (Adjacency List):
    // - Se vale 'null', significa che questo nodo non ha padri: è un APPARATO (Radice).
    // - Se contiene un numero (es. 23234), significa che è un ENTE (Figlio), 
    //   e quel numero è l'Id dell'Apparato o dell'Ente padre a cui è collegato.
    public int? ParentId { get; set; }
}