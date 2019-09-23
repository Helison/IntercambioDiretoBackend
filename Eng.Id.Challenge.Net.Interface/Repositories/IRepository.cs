using Eng.Id.Challenge.Net.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Eng.Id.Challenge.Net.Interface.Repositories
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        long Count();

        long Count(Expression<Func<TEntity, bool>> predicate);

        IQueryable<TEntity> GetAll();

        IQueryable<TEntity> GetAll(List<Expression<Func<TEntity, object>>> includes);

        IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate);

        TEntity GetSingle(Expression<Func<TEntity, bool>> predicate);

        TEntity GetById(int id);

        TEntity GetById(int id, List<Expression<Func<TEntity, object>>> includes);

        TEntity FindByKey(params object[] key);

        void Update(TEntity obj);

        TEntity Add(TEntity obj);

        void Remove(Expression<Func<TEntity, bool>> predicate);

        void Remove(TEntity entity);

        bool Any(Expression<Func<TEntity, bool>> predicate);

        void UpdateRange(params object[] entities);
    }
}