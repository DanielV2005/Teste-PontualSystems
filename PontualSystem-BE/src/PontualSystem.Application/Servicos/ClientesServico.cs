using FluentValidation;
using PontualSystem.Application.Extensions;
using PontualSystem.Application.Interfaces;
using PontualSystem.Application.Requests;
using PontualSystem.Application.Responses;
using PontualSystem.Domain.Interfaces;

namespace PontualSystem.Application.Servicos;

public class ClientesServico : IClientesServico
{
    private readonly IClientesRepositorio _clientesRepositorio;
    private readonly IValidator<ClienteRequest> _validator;
    public ClientesServico(IClientesRepositorio clientesRepositorio, IValidator<ClienteRequest> validator)
    {
        _clientesRepositorio = clientesRepositorio;
        _validator = validator;
    }
    public async Task<ClienteResponse> BuscarAsync(long idCliente)
    {
        var cliente = await _clientesRepositorio.BuscarAsync(idCliente);
        var clienteResponse = cliente.ToResponse();
        return clienteResponse;
    }

    public async Task<List<ClienteResponse>> ListarAsync()
    {
        var clientes = await _clientesRepositorio.ListarAsync();
        return clientes.ToResponse();
    }

    public async Task<ClienteResponse> InserirAsync(ClienteRequest clienteRequest)
    {
        var cliente = clienteRequest.ToEntity();
        var clienteInserido = await _clientesRepositorio.InserirAsync(cliente);
        var clienteResponse = clienteInserido.ToResponse();
        return clienteResponse;
    }

    public async Task<int> AtualizarAsync(ClienteRequest clienteRequest, long id)
    {
        var cliente = await _clientesRepositorio.BuscarAsync(id);
        if (cliente.Id == 0)
            return 0;

        cliente.NomeFantasia = clienteRequest.NomeFantasia;
        cliente.RazaoSocial = clienteRequest.RazaoSocial;
        cliente.CNPJ = clienteRequest.CNPJ;
        cliente.Email = clienteRequest.Email;
        cliente.Telefone = clienteRequest.Telefone;
        cliente.DataCadastro = DateTime.Now;

        return await _clientesRepositorio.AtualizarAsync(cliente);
    }

    public async Task<int> DeletarAsync(long id)
    {
        var cliente = await _clientesRepositorio.BuscarAsync(id);
        if (cliente.Id == 0)
            return 0;
        return await _clientesRepositorio.DeletarAsync(cliente);
    }
}