
using CompraProgramada.Domain.Exceptions;
namespace CompraProgramada.Domain.Entities;

public class Cliente
{
    public long Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string CPF { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public decimal ValorMensal { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime DataAdesao { get; private set; }

    public ContaGrafica? ContaGrafica { get; private set; }

    protected Cliente() { }

    public static Cliente Criar(string nome, string cpf, string email, decimal valorMensal)
    {
        if (valorMensal < 100)
            throw new DomainException("O valor mensal mínimo é de R$ 100,00.", "VALOR_MENSAL_INVALIDO");

        return new Cliente
        {
            Nome = nome,
            CPF = cpf.Replace(".", "").Replace("-", ""),
            Email = email,
            ValorMensal = valorMensal,
            Ativo = true,
            DataAdesao = DateTime.UtcNow
        };
    }

    public void AlterarValorMensal(decimal novoValor)
    {
        if (novoValor < 100)
            throw new DomainException("O valor mensal mínimo é de R$ 100,00.", "VALOR_MENSAL_INVALIDO");
        ValorMensal = novoValor;
    }

    public void Desativar() => Ativo = false;

    public decimal ValorParcela => ValorMensal / 3m;
}
