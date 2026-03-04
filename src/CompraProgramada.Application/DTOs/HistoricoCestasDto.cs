namespace CompraProgramada.Application.DTOs;

public record HistoricoCestasDto(
    IEnumerable<CestaAtualDto> Cestas
);