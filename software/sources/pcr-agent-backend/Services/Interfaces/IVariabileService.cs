using pcr_agent_backend.DTOs;

namespace pcr_agent_backend.Services.Interfaces;

public interface IVariabileService
{
    //Metodo per fetchare Variabili in base al Template Device
    IEnumerable<VariabileDto> GetByDeviceType(string deviceType);

    //Metodo per aggiungere una Variabile a un Template Device
    VariabileDto? Add(CreaVariabileDto dto, out string errore);

    // Metodo per eliminare una variabile
    bool Delete(int id);
}