using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Reflection.Metadata.Ecma335;
using Task1.core.Dtos;
using Task1.core.Request;
using Task1.persistence;
using Task1.persistence.Data;


namespace Task1.service.Service
{
    public sealed class StateService
    {
        private readonly AppDbContext _dbcontext;
        private readonly ILogger<StateService> _Logger;
        public StateService(AppDbContext dbcontext, ILogger<StateService> logger)
        {
            _dbcontext = dbcontext ?? throw new ArgumentNullException(nameof(dbcontext));
            _Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public IEnumerable<StateDto> GetStateList()
        {
            try
            {
                IReadOnlyList<StateDto> states = _dbcontext.State
                    .Select(s => new StateDto(
                        s.id,
                        s.name,
                        s.code
                        )).ToList();

                return states;
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "An error occurred while retrieving the state list.");

            }
            return null;

        }
        public List<StateDto> SaveState(List<StateRequest> requests)
        {

                List<StateDto> result = new List<StateDto>();
                foreach (var request in requests)
                {
                    if (request.isDelete)
                    {
                        State? Deletestate = _dbcontext.State
                            .FirstOrDefault(s => s.id == request.id);

                      
                            if (Deletestate != null)
                            {
                                _dbcontext.State.Remove(Deletestate);

                            }
                            continue;
                    

                    }
                    if (request.id == 0)
                    {

        

                        State newState = new() { name = request.name, code = request.code };

                        _dbcontext.State.Add(newState);

                        result.Add(new StateDto(newState.id, newState.name, newState.code));
                        continue;

                    }
                    State? existingState = _dbcontext.State
                        .FirstOrDefault(s => s.id == request.id);

                    if (existingState != null)
                    {
                        existingState.name = request.name;
                        existingState.code = request.code;

                        result.Add(new StateDto(
                        existingState.id,
                        existingState.name,
                        existingState.code));

                    }
                }
                _dbcontext.SaveChanges();
                return result;

        }



       public StateDto? DelState(int id)
            {
                try
                {
                    State? stateToDelete = _dbcontext.State.FirstOrDefault(s => s.id == id);
                    if (stateToDelete != null)
                    {
                        throw new KeyNotFoundException($"Cannot find this Id {id}");
                    }
                    _dbcontext.State.Remove(stateToDelete);
                    _dbcontext.SaveChanges();
                    StateDto newState = new
                        (stateToDelete.id,
                        stateToDelete.name,
                        stateToDelete.code
                        );
                    return newState;
                }

            catch (Exception ex)
            {
                _Logger.LogError(ex, "An error occurred while deleting the state with ID {StateId}.", id);
            }
            return null;

        
        
        }
    }
}



 

