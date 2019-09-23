using Eng.Id.Challenge.Net.Domain.Entities;
using Eng.Id.Challenge.Net.Interface.Dtos;
using Omu.ValueInjecter;
using System.Collections.Generic;
using IMapper = Eng.Id.Challenge.Net.Interface.IMapper;

namespace Eng.Id.Challenge.Net.IoC
{
    public class ValueInjectorMapper : IMapper
    {
        public ValueInjectorMapper() =>
             InitializeMapping();

        public TDestination Map<TDestination>(object source) =>
         Omu.ValueInjecter.Mapper.Map<TDestination>(source);

        private void InitializeMapping()
        {
            var autoMapperConfiguration = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Exchange, ExchangeDto>();
                cfg.CreateMap<School, SchoolDto>()
                .ForMember(x => x.Country, p => p.MapFrom(s => s.City.Country.Name))
                .ForMember(x => x.City, p => p.MapFrom(s => s.City.Country.Name));
            });

            var mapper = autoMapperConfiguration.CreateMapper();

            Mapper.AddMap<School, SchoolDto>(item => mapper.Map<SchoolDto>(item));
            Mapper.AddMap<List<School>, List<SchoolDto>>(item => mapper.Map<List<SchoolDto>>(item));
        }
    }
}