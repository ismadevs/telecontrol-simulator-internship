using System.Text.Json.Serialization; // Necessario per l'attributo [JsonPropertyName] usato per la serializzazione verso l'API esterna

namespace pcr_agent_backend.DTOs; 

// 1. DTO DI INPUT (DA REACT AL NOSTRO BACKEND)

// Questa classe rappresenta il pacchetto JSON esatto che il Frontend ci invierà
public class StartSimulazioneDto
{
    // L'ID dell'Apparato selezionato dall'utente (corrisponde al campo 'device' per Simone)
    public int ApparatoId { get; set; } 

    // --- NUOVO: INTERVALLO GLOBALE ---
    // Quanti secondi il Backend deve aspettare tra un ciclo e l'altro
    public int IntervalloSecondi { get; set; } = 5;
    
    // La lista di tutte le variabili che l'utente ha spuntato nella modale React
    // Inizializzata a lista vuota per evitare errori di NullReference
    public List<VariabileSimulataDto> Variabili { get; set; } = new();
}

// Questa classe rappresenta la singola riga compilata dall'utente nella modale
public class VariabileSimulataDto
{
    // L'ID della variabile nel nostro database locale (corrisponde al campo 'object' per Simone)
    public int VariabileId { get; set; } 

    public string KDescription { get; set; } = string.Empty;

    // Indica se la variabile è un Allarme ("2") o una Misura ("3")
    public string Level { get; set; } = string.Empty; 

    // Il valore statico di base. Per L2 sarà 0 o 1. Per L3 sarà il valore numerico fisso.
    public double Valore { get; set; } 

    // La severità dell'evento. Default a "L" (Low), ma l'utente può scegliere "M" o "H"
    public string Severity { get; set; } = "L"; 

    // --- NUOVI CAMPI PER LA LOGICA AVANZATA ---
    
    // FLAG LIVELLO 2: Se true, il Backend ignorerà "Valore" e alternerà 0 e 1 a ogni ciclo
    public bool OndaQuadra { get; set; } = false; 

    // FLAG LIVELLO 3: Se true, il Backend ignorerà "Valore" e genererà un numero tra ValoreMin e ValoreMax
    public bool UsaRandom { get; set; } = false; 

    // Il limite inferiore per la generazione del valore randomico (L3)
    public double ValoreMin { get; set; } 

    // Il limite superiore per la generazione del valore randomico (L3)
    public double ValoreMax { get; set; } 

    // --- CONFIGURAZIONE TEMPORALE ---
    
    // Se true, il Backend inserirà questa variabile nel loop infinito. Se false, la invierà una volta sola.
    public bool InviaRipetutamente { get; set; } = false;
}

// 2. MODELLI DI OUTPUT (DAL NOSTRO BACKEND A SIMONE)

// Classe base per evitare di ripetere i campi comuni tra Livello 2 e Livello 3
public class RawDataRequestBase
{
    // Il formato temporale esatto richiesto dall'API di Simone (ISO 8601)
    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = string.Empty;

    // Modalità di default fissa a 0 come da specifiche
    [JsonPropertyName("mode")]
    public int Mode { get; set; } = 0;

    // L'identificativo dell'apparato
    [JsonPropertyName("device")]
    public long Device { get; set; }
}

// Payload specifico per le variabili di Livello 2 (Allarmi)
public class RawDataLevel2Request : RawDataRequestBase
{
    // La lista degli allarmi da notificare
    [JsonPropertyName("variables")]
    public List<VariableLevel2> Variables { get; set; } = new();
}

// Struttura esatta richiesta da Simone per una singola variabile L2
public class VariableLevel2
{
    // Il nome della variabile
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    // Il valore booleano dell'allarme (obbligatorio intero: 0 o 1)
    [JsonPropertyName("value")]
    public int Value { get; set; }

    // L'identificativo della variabile
    [JsonPropertyName("object")]
    public long Object { get; set; }

    // Il livello di criticità dell'allarme
    [JsonPropertyName("severity")]
    public string Severity { get; set; } = "L";
}

// Payload specifico per le variabili di Livello 3 (Misure)
public class RawDataLevel3Request : RawDataRequestBase
{
    // La lista delle misurazioni telemetriche
    [JsonPropertyName("variables")]
    public List<VariableLevel3> Variables { get; set; } = new();
}

// Struttura esatta richiesta da Simone per una singola variabile L3
public class VariableLevel3
{
    // Il valore telemetrico (in virgola mobile, es. 42.5)
    [JsonPropertyName("value")]
    public double Value { get; set; }

    // L'identificativo della variabile
    [JsonPropertyName("object")]
    public long Object { get; set; }

    // Il nome della variabile
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    // La severità (default H per le misure come da vecchi appunti, ma può variare)
    [JsonPropertyName("severity")]
    public string Severity { get; set; } = "H";
}