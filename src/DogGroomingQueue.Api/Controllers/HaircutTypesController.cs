using DogGroomingQueue.Application.DTOs.Responses;
using DogGroomingQueue.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogGroomingQueue.Api.Controllers;

[ApiController]
[Route("api/haircut-types")]
[Authorize]
public class HaircutTypesController : ControllerBase
{
    private readonly IHaircutTypeRepository _haircutTypeRepository;

    public HaircutTypesController(IHaircutTypeRepository haircutTypeRepository)
    {
        _haircutTypeRepository = haircutTypeRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var types = await _haircutTypeRepository.GetAllAsync();
        var response = types.Select(t => new HaircutTypeResponse
        {
            Id = t.Id,
            Name = t.Name,
            DurationMinutes = t.DurationMinutes,
            BasePriceILS = t.BasePriceILS
        }).ToList();

        return Ok(response);
    }
}
