using PontualSystem.Domain.Entities;

namespace PontualSystem.Domain.Interfaces;

public interface IClientesRepositorio
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente> BuscarAsync(long idCliente);
    Task<Cliente> InserirAsync(Cliente cliente);
    Task<int> AtualizarAsync(Cliente cliente);
    Task<int> DeletarAsync(Cliente cliente);
}