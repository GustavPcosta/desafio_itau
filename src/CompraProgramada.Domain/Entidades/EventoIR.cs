using CompraProgramada.Domain.Exceptions;

namespace CompraProgramada.Domain.Entities;

public enum TipoEventoIR { DEDO_DURO, IR_VENDA }

public class EventoIR
{
    public long Id { get; private set; }
    public long ClienteId { get; private set; }
    public TipoEventoIR Tipo { get; private set; }
    public decimal ValorBase { get; private set; }
    public decimal ValorIR { get; private set; }
    public bool PublicadoKafka { get; private set; }
    public DateTime DataEvento { get; private set; }

    protected EventoIR() { }

    public static EventoIR CriarDedoDuro(long clienteId, decimal valorOperacao) => new()
    {
        ClienteId = clienteId,
        Tipo = TipoEventoIR.DEDO_DURO,
        ValorBase = valorOperacao,
        ValorIR = valorOperacao * 0.00005m,
        DataEvento = DateTime.UtcNow
    };

    public static EventoIR CriarIRVenda(long clienteId, decimal lucroLiquido) => new()
    {
        ClienteId = clienteId,
        Tipo = TipoEventoIR.IR_VENDA,
        ValorBase = lucroLiquido,
        ValorIR = lucroLiquido > 0 ? lucroLiquido * 0.20m : 0,
        DataEvento = DateTime.UtcNow
    };

    public void MarcarPublicado() => PublicadoKafka = true;
}