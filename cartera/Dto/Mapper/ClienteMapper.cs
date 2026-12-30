using cartera.Dto.Requets;
using cartera.Dto.Response;
using cartera.Model;

namespace cartera.Dto.Mapper
{
    public static class ClienteMapper
    {
        public static Cliente toEntity(this ClienteRequets entity) => new()
        {
            Identificacion = entity.Identificacion,
            Nombre = entity.Nombre,
            Email = entity.Email
        };

        public static IEnumerable<ClienteResponse> toResponse(this IEnumerable<Cliente> dto) => dto.Select(x => x.toResponse());

        public static ClienteResponse toResponse(this Cliente dto) => new()
        {
            Id = dto.Id,
            Identificacion = dto.Identificacion,
            Nombre = dto.Nombre,
            Email = dto.Email
        };

        public static Cliente toEntity(this ActualizaClienteRequets entity, int id) => new()
        {
            Id = id,
            Identificacion = entity.Identificacion,
            Nombre = entity.Nombre,
            Email = entity.Email
        };

    }
}
