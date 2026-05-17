namespace pcr_agent_backend.Services.Interfaces;

public interface ISyncService
{
    // Questo è il contratto: il controller potrà chiamare solo questo metodo
    Task<string> EseguiSincronizzazioneAsync();
}