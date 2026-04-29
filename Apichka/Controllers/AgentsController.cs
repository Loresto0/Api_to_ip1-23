using Apichka.Context;
using Apichka.Dtos;
using Apichka.Interfaces;
using Apichka.Models;
using Apichka.Reposytory;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apichka.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowAll")]
    public class AgentsController : ControllerBase
    {
        private readonly IAgentReposytory _agentReposytory;
        public AgentsController()
        {
            _agentReposytory = new AgentReposytory();
        }

        [HttpGet("GetAllAgents")]
        public async Task<IActionResult> GetAllAgents()
        {
            var listAgents = await _agentReposytory.GetAllAgents();

            return Ok(listAgents);
        }

        [HttpGet("GetOneAgent/{id}")]
        public async Task<IActionResult> GetOneAgent([FromRoute] int id)
        {
            if (id != 0)
            {
                var agent = await _agentReposytory.GetOneAgentAsync(id);

                if (agent == null)
                    return BadRequest("400");

                return Ok(agent);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("PostNewAgent")]
        public async Task<StatusCodeResult> PostNewAgent([FromBody] ClientDto clientDto)
        {
            if (clientDto != null)
            {
                try
                {
                    await _agentReposytory.PostNewAgentAsync(clientDto);
                    return StatusCode(200);
                }
                catch
                {
                    return BadRequest();
                }

            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut("PutAgent")]
        public async Task<IActionResult> PutAgent([FromQuery] int id, [FromBody] ClientDto clientDto)
        {
            try
            {
                await _agentReposytory.PutAgentAsync(id, clientDto);
                return StatusCode(200);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DelAgent/{id}")]
        public async Task<IActionResult> DelAgent([FromRoute] int id)
        {
            if (id == 0)
                return BadRequest("Уникальный номер не может быть равен нулю");

            try
            {
                await _agentReposytory.DelAgentAsync(id);
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}
