using Apichka.Context;
using Apichka.Dtos;
using Apichka.Interfaces;
using Apichka.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Apichka.Reposytory
{
    public class AgentReposytory : IAgentReposytory
    {
        private readonly AgentsContext _agentsContext;
        public AgentReposytory()
        {
            _agentsContext = new AgentsContext();
        }
        public async Task DelAgentAsync(int id)
        {
            var client = await _agentsContext.Clients.Include(x => x.IdGenderNavigation)
                .FirstOrDefaultAsync(x => x.Idclient == id);

            _agentsContext.Clients.Remove(client);
            await _agentsContext.SaveChangesAsync();
        }

        public async Task<List<ClientDto>> GetAllAgents()
        {
            var listAgents = await _agentsContext.Clients.Include(x => x.IdGenderNavigation)
                .Select(x => new ClientDto()
                {
                    Idclient = x.Idclient,
                    Firstname = x.Firstname,
                    Lastname = x.Lastname,
                    Patronomyc = x.Patronomyc,
                    IdGender = x.IdGender,
                    Namegender = x.IdGenderNavigation.Namegender
                })
                .ToListAsync();

            return listAgents;
        }

        public async Task<ClientDto> GetOneAgentAsync(int id)
        {
            var agent = await _agentsContext.Clients.Include(x => x.IdGenderNavigation)
                                                             .Select(x => new ClientDto()
                                                             {
                                                                 Idclient = x.Idclient,
                                                                 Firstname = x.Firstname,
                                                                 Lastname = x.Lastname,
                                                                 Patronomyc = x.Patronomyc,
                                                                 IdGender = x.IdGender,
                                                                 Namegender = x.IdGenderNavigation.Namegender
                                                             })
                                                             .FirstOrDefaultAsync(x => x.Idclient == id);
            return agent!;
        }

        public async Task PostNewAgentAsync(ClientDto clientDto)
        {
            Client client = new Client()
            {
                Idclient = clientDto.Idclient,
                Firstname = clientDto.Firstname,
                Lastname = clientDto.Lastname,
                Patronomyc = clientDto.Patronomyc,
                IdGender = clientDto.IdGender
            };

            _agentsContext.Clients.Add(client);
            await _agentsContext.SaveChangesAsync();
        }

        public async Task PutAgentAsync(int id, ClientDto clientDto)
        {
            var client = await _agentsContext.Clients.Include(x => x.IdGenderNavigation)
               .FirstOrDefaultAsync(x => x.Idclient == id);

            client.Firstname = clientDto.Firstname;
            client.Lastname = clientDto.Lastname;
            client.Patronomyc = clientDto.Patronomyc;
            client.IdGender = clientDto.IdGender;

            _agentsContext.Clients.Update(client);
            await _agentsContext.SaveChangesAsync();
        }
    }
}
