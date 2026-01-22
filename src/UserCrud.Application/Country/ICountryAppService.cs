using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Country.Dto;
using UserCrud.Student.Dto;

namespace UserCrud.Country
{
    public interface ICountryAppService
    {
        Task<List<CountryDto>> GetAllAsync();
        Task<CountryDto> CreateAsync(CreateCountryDto input);
        Task<CountryDto> UpdateAsync(UpdateCountryDto input);
        Task DeleteAsync(EntityDto<int> input);

    }
}
