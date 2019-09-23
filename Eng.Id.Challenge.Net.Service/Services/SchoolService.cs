using Eng.Id.Challenge.Net.Domain.Entities;
using Eng.Id.Challenge.Net.Interface;
using Eng.Id.Challenge.Net.Interface.Dtos;
using Eng.Id.Challenge.Net.Interface.Repositories;
using Eng.Id.Challenge.Net.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Eng.Id.Challenge.Net.Service.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly IRepository<School> repository;
        private readonly IMapper mapper;

        public SchoolService(IRepository<School> repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        public SchoolDto Add(SchoolDto entity)
        {
            throw new NotImplementedException();
        }

        public ICollection<SchoolDto> GetAll()
        {
            var includes = new List<Expression<Func<School, object>>>()
            {
                x => x.City,
                x => x.City.Country
            };

            var result = repository.GetAll(includes).ToList();
            return mapper.Map<List<SchoolDto>>(result);
        }

        public SchoolDto GetSingle(int id)
        {
            var includes = new List<Expression<Func<School, object>>>()
            {
                x => x.City,
                x => x.City.Country
            };

            return mapper.Map<SchoolDto>(repository.GetById(id, includes));
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(SchoolDto item)
        {
            throw new NotImplementedException();
        }
    }
}