using Microsoft.AspNetCore.Mvc;
using PontualSystem.Application.Interfaces;
using PontualSystem.Application.Requests;

namespace PontualSystem.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClientesServico _clientesServico;
    public ClientesController(IClientesServico clientesServico)
    {
        _clientesServico = clientesServico;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var retorno = await _clientesServico.ListarAsync();
        return Ok(retorno);
    }

    [HttpGet("{idCliente}")]
    public async Task<IActionResult> Buscar(long idCliente)
    {
        var retorno = await _clientesServico.BuscarAsync(idCliente); 
        return Ok(retorno);
    }

    [HttpPost]
    public async Task<IActionResult> Inserir([FromBody] ClienteRequest clienteRequest)
    {
        var retorno = await _clientesServico.InserirAsync(clienteRequest);
        return Ok(retorno);
    }

    [HttpPut("{idCliente}")]
    public async Task<IActionResult> Atualizar([FromBody] ClienteRequest clienteRequest, long idCliente)
    {
        var retorno = await _clientesServico.AtualizarAsync(clienteRequest, idCliente);
        return Ok(retorno);
    }
    
    [HttpDelete("{idCliente}")]
    public async Task<IActionResult> Delete(long idCliente)
    {
        var retorno = await _clientesServico.DeletarAsync(idCliente);
        return Ok(retorno);
    }
}