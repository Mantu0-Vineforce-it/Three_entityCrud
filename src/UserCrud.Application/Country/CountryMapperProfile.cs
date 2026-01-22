using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Country.Dto;
using UserCrud.Student.Dto;

namespace UserCrud.Country
{
    public class CountryMapperProfile:Profile
    {
        public CountryMapperProfile()
        {
            CreateMap<Dto.CreateCountryDto, Countries>();
            CreateMap< UpdateCountryDto, Countries>();
            CreateMap<Countries, CountryDto>();
        }

    }
}
