using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Country;
using UserCrud.Country.Dto;
using UserCrud.State.Dto;

namespace UserCrud.State
{
    public class StateMapperProfile:Profile
    {

        public StateMapperProfile()
        {
            CreateMap<Dto.CreateStateDto, States.State>();
            CreateMap<UpdateCountryDto, States.State>();
            CreateMap<States.State, StateDto>();
        }

    }
}
