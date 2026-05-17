using Microsoft.AspNetCore.Mvc;
using pcr_agent_backend.DTOs;
using pcr_agent_backend.Services.Interfaces;

namespace pcr_agent_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TemplateDeviceController : ControllerBase {
    private readonly ITemplateDeviceService _templateService;

    public TemplateDeviceController(ITemplateDeviceService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TemplateDeviceDto>> GetAll()
    {
        var templates = _templateService.GetAll();
        return Ok(templates);
    }
}