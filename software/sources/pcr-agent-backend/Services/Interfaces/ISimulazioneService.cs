using pcr_agent_backend.DTOs;

namespace pcr_agent_backend.Services.Interfaces;

public interface ISimulazioneService
{
    // Metodo per avviare una simulazione
    // - request: contiene i parametri necessari per avviare la simulazione (DTO in ingresso)
    // - return: true se la simulazione parte correttamente, false in caso di errore
    bool AvviaSimulazione(StartSimulazioneDto request, out string errore);
    
    // Metodo per fermare la simulazione di un singolo apparato.
    // Ritorna true se la simulazione era attiva ed è stata fermata, false se non era registrata.
    bool FermaSimulazione(int apparatoId);
}