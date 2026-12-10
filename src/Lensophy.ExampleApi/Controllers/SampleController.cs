using Lensophy.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Lensophy.ExampleApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SampleController : ControllerBase
{
    private readonly LensophyService _lensophyService;

    public SampleController(LensophyService lensophyService) => _lensophyService = lensophyService;

    [HttpPost(Name = "Analyse")]
    public async Task<ActionResult<ContentAnalysed>> Analyse([FromBody]ContentAnalyse contentToAnalyse, CancellationToken cancellationToken)
    {
        try
        {
            return await _lensophyService.AnalyseAsync(contentToAnalyse, cancellationToken);
        }
        catch (ArgumentException exception) when (exception.ParamName == nameof(ContentAnalyse.Philosophers))
        {
            ModelState.AddModelError(nameof(ContentAnalyse.Philosophers), exception.Message);
            return ValidationProblem(ModelState);
        }
    }
}