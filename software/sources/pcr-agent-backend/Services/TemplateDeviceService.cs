using pcr_agent_backend.DTOs;
using pcr_agent_backend.Services.Interfaces;
using pcr_agent_backend.Data; 

namespace pcr_agent_backend.Services;

public class TemplateDeviceService : ITemplateDeviceService 
{
    private readonly AppDbContext _context;

    // Iniettare il database nel servizio
    public TemplateDeviceService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<TemplateDeviceDto> GetAll()
    {
        // Recuperiamo i template dal database e li trasformiamo in DTO
        return _context.TemplateDevices
            .Select(t => new TemplateDeviceDto
            {
                Id = t.Id,
                Name = t.Name
            })
            .ToList();
    }
}