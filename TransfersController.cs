using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Wiremit.Models;
using Wiremit.Services;

[ApiController]
[Route("Wiremit")]
public class TransfersController : Controller
{
    public TransfersController(TransferService transferService)
    {
        // initialize database
        transferService.initialiaseDatabase();
    }

    // [HttpGet("health")]
    // public async Task<IActionResult> GetHealth(TransferService transferService)
    // {
    //     return Ok();
    // }

    // [HttpPost("transfers")]
    // public async Task<IActionResult> Transfer(
    //     [FromBody] Transfer transfer,
    //     TransferService transferService
    // )
    // {
    //     return Ok();
    // }

    // [HttpGet("transfers/{id}")]
    // public async Task<IActionResult> GetTransfer(string id, TransferService transferService)
    // {
    //     return Ok();
    // }

    // [HttpPatch("transfers/{id}/cancel")]
    // public async Task<IActionResult> CancelTransfer(string id, TransferService transferService)
    // {
    //     return Ok();
    // }

    // [HttpGet("customers/{id}/transfers")]
    // public async Task<IActionResult> GetCustomerTransfers(long id, TransferService transferService)
    // {
    //     return Ok();
    // }
}
