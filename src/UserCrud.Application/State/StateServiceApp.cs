using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserCrud.State.Dto;
using UserCrud.Student.Dto;

namespace UserCrud.Student
{
    [AbpAuthorize]
    public class StateAppService : ApplicationService
    {
        private readonly IRepository<States.State, int> _stateRepository;
        private readonly IRepository<Country.Countries, int> _countryRepository;
        private readonly IRepository<Students.Student, int> _studentRepository;

        public StateAppService(
            IRepository<States.State, int> stateRepository,
            IRepository<Country.Countries, int> countryRepository,
            IRepository<Students.Student, int> studentRepository)
        {
            _stateRepository = stateRepository;
            _countryRepository = countryRepository;
            _studentRepository = studentRepository;
        }

        // ✅ Get all states with related country and student
        public async Task<List<StateDto>> GetAllAsync()
        {
            var states = await _stateRepository.GetAll()
                .Select(s => new StateDto
                {
                    name = s.name,
                    CountryId = s.CountryId
                })
                .ToListAsync();

            return states;
        }


        // ✅ Create a new state under a country
        public async Task CreateAsync(CreateStateDto input)
        {
            var country = await _countryRepository.GetAsync(input.CountryId);
            if (country == null)
            {
                throw new UserFriendlyException("Country not found.");
            }

            var state = new States.State
            {
                name = input.name,
                CountryId = country.Id
            };

            await _stateRepository.InsertAsync(state);
        }

        // ✅ Delete a state by ID
        public async Task DeleteAsync(EntityDto<int> input)
        {
            var state = await _stateRepository.FirstOrDefaultAsync(input.Id);
            if (state == null)
            {
                throw new UserFriendlyException("State not found.");
            }

            await _stateRepository.DeleteAsync(state);
        }
    }
}
