using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Student.Dto;

namespace UserCrud.State
{
    public interface IStateAppService
    {
        
        Task<List<StudentDto>> GetAllAsync();
        Task<StudentDto> CreateAsync(CreateStudentDto input);
        Task<StudentDto> UpdateAsync(UpdateStudentDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}

