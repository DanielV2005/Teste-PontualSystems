using PontualSystem.Application.Requests;
using PontualSystem.Application.Responses;
using PontualSystem.Domain.Entities;

namespace PontualSystem.Application.Extensions;

public static class ClienteExtension
{
    public static ClienteResponse ToResponse(this Cliente cliente)
    {
        var clienteResponse = new ClienteResponse
        {
            Id = cliente.Id,
            NomeFantasia = cliente.NomeFantasia,
            RazaoSocial = cliente.RazaoSocial,
            CNPJ = cliente.CNPJ,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataCadastro = cliente.DataCadastro
        };

        return clienteResponse;
    }

    public static List<ClienteResponse> ToResponse(this List<Cliente> clientes)
    {
        return clientes.Select(x => new ClienteResponse
        {
            Id = x.Id,
            NomeFantasia = x.NomeFantasia,
            RazaoSocial = x.RazaoSocial,
            CNPJ = x.CNPJ,
            Email = x.Email,
            Telefone = x.Telefone,
            DataCadastro = x.DataCadastro
        }).ToList();
    }

    public static Cliente ToEntity(this ClienteRequest clienteRequest)
    {
        var cliente = new Cliente
        {
            NomeFantasia = clienteRequest.NomeFantasia,
            RazaoSocial = clienteRequest.RazaoSocial,
            CNPJ = clienteRequest.CNPJ,
            Email = clienteRequest.Email,
            Telefone = clienteRequest.Telefone,
            DataCadastro = DateTime.Now
        };

        return cliente;
    }
}