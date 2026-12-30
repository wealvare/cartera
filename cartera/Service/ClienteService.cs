using cartera.Model;
using cartera.Repository;

namespace cartera.Service
{
    public class ClienteService
    {
        public readonly ClienteRepository _repository;

        public ClienteService(ClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Cliente>> ObtenerCliente()
        {
            return await _repository.Obtener();
        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            return await _repository.ObtenerPorId(id);
        }

        public async Task<int> Crear(Cliente cliente)
        {
            return await _repository.Crear(cliente);
        }

        public async Task<bool> Actualizar(Cliente cliente)
        {
            return await _repository.Actualizar(cliente);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repository.Eliminar(id);
        }
    }
}
