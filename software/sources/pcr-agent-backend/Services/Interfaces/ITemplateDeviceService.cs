using pcr_agent_backend.DTOs;

namespace pcr_agent_backend.Services.Interfaces;

public interface ITemplateDeviceService
{
    // Restituisce tutti i modelli disponibili per popolare la tendina nel FE
    IEnumerable<TemplateDeviceDto> GetAll();
}