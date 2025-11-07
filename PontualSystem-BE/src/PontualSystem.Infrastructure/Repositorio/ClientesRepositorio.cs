using Microsoft.EntityFrameworkCore;
using PontualSystem.Domain.Entities;
using PontualSystem.Domain.Interfaces;
using PontualSystem.Infrastructure.Context;

namespace PontualSystem.Infrastructure.Repositorio;

public class ClientesRepositorio : IClientesRepositorio
{
    private readonly AppDbContext _appDbContext;
    public ClientesRepositorio(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        var clientes = await _appDbContext.Clientes.ToListAsync();
        return clientes;
    }

    public async Task<Cliente> BuscarAsync(long idCliente)
    {
        var cliente = await _appDbContext.Clientes.Where(x => x.Id == idCliente).FirstOrDefaultAsync();
        return cliente ?? new Cliente();
    }

    public async Task<Cliente> InserirAsync(Cliente cliente)
    {
        var clienteInserido = _appDbContext.Clientes.Add(cliente);
        await _appDbContext.SaveChangesAsync();
        return clienteInserido.Entity;
    }

    public async Task<int> AtualizarAsync(Cliente cliente)
    {
        _appDbContext.Clientes.Update(cliente);
        return await _appDbContext.SaveChangesAsync();
    }

    public async Task<int> DeletarAsync(Cliente cliente)
    {
       _appDbContext.Clientes.Remove(cliente);
        return await _appDbContext.SaveChangesAsync();
    }
}