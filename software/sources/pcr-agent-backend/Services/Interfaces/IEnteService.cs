using pcr_agent_backend.DTOs;

namespace pcr_agent_backend.Services.Interfaces;

public interface IEnteService
{
    // Recupera tutti gli enti associati a un apparato specifico
    IEnumerable<EnteDto> GetByApparatoId(int apparatoId);

    // Modificato per usare il nuovo CreaEnteDto (che contiene il TemplateDeviceId)
    EnteDto? Add(CreaEnteDto dto, out string errore);

    // Modifica un ente esistente
    EnteDto? Update(int id, ModificaEnteDto dto, out string errore);

    // Elimina un ente restituendo true se ha successo
    bool Delete(int id, out string errore);
}