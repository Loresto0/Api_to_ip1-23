using Apichka.Dtos;
using Apichka.Models;

namespace Apichka.Interfaces
{
    public interface IAgentReposytory
    {
        public Task<List<ClientDto>> GetAllAgents();

        public Task<ClientDto> GetOneAgentAsync(int id);

        public Task PostNewAgentAsync(ClientDto clientDto);

        public Task PutAgentAsync(int id, ClientDto clientDto);

        public Task DelAgentAsync(int id);
    }
}
