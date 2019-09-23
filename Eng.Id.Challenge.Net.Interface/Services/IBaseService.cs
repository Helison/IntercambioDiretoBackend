using Eng.Id.Challenge.Net.Domain;
using Eng.Id.Challenge.Net.Interface.Dtos;
using System.Collections.Generic;

namespace Eng.Id.Challenge.Net.Interface.Services
{
    public interface IBaseService<T, TDto> where T : BaseEntity where TDto : BaseDto
    {
        TDto Add(TDto entity);

        TDto GetSingle(int id);

        void Remove(int id);

        ICollection<TDto> GetAll();

        void Update(TDto item);
    }
}