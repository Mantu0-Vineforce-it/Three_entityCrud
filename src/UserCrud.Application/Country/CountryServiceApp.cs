using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserCrud.Country.Dto;

namespace UserCrud.Country
{
    public class CountryAppService : ApplicationService
    {
        private readonly IRepository<Countries, int> _countryRepository;

        public CountryAppService(IRepository<Countries, int> countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public async Task<CountryDto> CreateAsync(CreateCountryDto input)
        {
            var country = ObjectMapper.Map<Countries>(input);

            await _countryRepository.InsertAsync(country);

            return ObjectMapper.Map<CountryDto>(country);
        }

        public async Task<List<CountryDto>> GetAllAsync()
        {
            var countries = await _countryRepository.GetAllListAsync();
            return ObjectMapper.Map<List<CountryDto>>(countries);
        }


        public async Task<CountryDto> UpdateAsync(UpdateCountryDto input)
        {
            var country = await _countryRepository.FirstOrDefaultAsync(input.Id);
            if (country == null)
                throw new UserFriendlyException("Country not found.");

            ObjectMapper.Map(input, country);
            await _countryRepository.UpdateAsync(country);
            return ObjectMapper.Map<CountryDto>(country);
        }

        public async Task DeleteAsync(EntityDto<int> input)
        {
            var country = await _countryRepository.FirstOrDefaultAsync(input.Id);
            if (country == null)
                throw new UserFriendlyException("Country not found.");

            await _countryRepository.DeleteAsync(country);
        }

    }

        
}
