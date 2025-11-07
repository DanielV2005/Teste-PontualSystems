using PontualSystem.Application.Requests;
using PontualSystem.Application.Responses;
using PontualSystem.Domain.Entities;

namespace PontualSystem.Application.Interfaces;

public interface IClientesServico
{
    Task<ClienteResponse> BuscarAsync(long idCliente);
    Task<List<ClienteResponse>> ListarAsync();
    Task<ClienteResponse> InserirAsync(ClienteRequest clienteRequest);
    Task<int> AtualizarAsync(ClienteRequest clienteRequest, long id);
    Task<int> DeletarAsync(long id);
}