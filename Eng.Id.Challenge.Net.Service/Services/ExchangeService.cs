using Eng.Id.Challenge.Net.Domain.Entities;
using Eng.Id.Challenge.Net.Interface;
using Eng.Id.Challenge.Net.Interface.Dtos;
using Eng.Id.Challenge.Net.Interface.Repositories;
using Eng.Id.Challenge.Net.Interface.Services;
using System;
using System.Collections.Generic;

namespace Eng.Id.Challenge.Net.Service.Services
{
    public class ExchangeService : IExchangeService
    {
        private readonly IRepository<Exchange> repository;
        private readonly IMapper mapper;

        public ExchangeService(IRepository<Exchange> repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        public ExchangeDto Add(ExchangeDto entity)
        {
            var result = repository.Add(mapper.Map<Exchange>(entity));
            return mapper.Map<ExchangeDto>(result);
        }

        public ICollection<ExchangeDto> GetAll()
        {
            return mapper.Map<ICollection<ExchangeDto>>(repository.GetAll());
        }

        public ExchangeDto GetSingle(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(ExchangeDto item)
        {
            throw new NotImplementedException();
        }
    }
}