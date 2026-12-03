using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementApi.FalsePositiveSamples;

// DELETE route is protected by an explicit authorization policy.
[ApiController]
[Route("api/inventory")]
[Authorize(Policy = "InventoryManagers")]
public sealed class AuthorizedInventoryController : ControllerBase
{
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => NoContent();
}
