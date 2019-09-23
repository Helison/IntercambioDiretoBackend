using Eng.Id.Challenge.Net.Interface.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Eng.Id.Challenge.Net.Domain.Persistence
{
    public class Repository<TEntity> : IDisposable,
         IRepository<TEntity> where TEntity : BaseEntity
    {
        public readonly IDContext context;

        public Repository(IDContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Dispose()
        {
            context.Dispose();
        }

        public TEntity Add(TEntity obj)
        {
            var local = context.Set<TEntity>();
            obj.CreatedAt = DateTime.Now;

            var newObject = local.Add(obj);
            context.SaveChanges();
            return newObject.Entity;
        }

        public bool Any(Expression<Func<TEntity, bool>> predicate)
        {
            return context.Set<TEntity>().Any(predicate);
        }

        public long Count()
        {
            return context.Set<TEntity>().Count();
        }

        public long Count(Expression<Func<TEntity, bool>> predicate)
        {
            return context.Set<TEntity>().Count(predicate);
        }

        public TEntity FindByKey(params object[] key)
        {
            return context.Set<TEntity>().Find(key);
        }

        public IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate)
        {
            return GetAll().Where(predicate);
        }

        public IQueryable<TEntity> GetAll()
        {
            return context.Set<TEntity>();
        }

        public IQueryable<TEntity> GetAll(List<Expression<Func<TEntity, object>>> includes)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }
            return query;
        }

        public TEntity GetById(int id, List<Expression<Func<TEntity, object>>> includes)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();
            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }

            return query.FirstOrDefault(x => x.Id == id);
        }

        public TEntity GetById(int id)
        {
            return context.Set<TEntity>().Find(id);
        }

        public TEntity GetSingle(Expression<Func<TEntity, bool>> predicate)
        {
            return context.Set<TEntity>().FirstOrDefault(predicate);
        }

        public void Remove(Expression<Func<TEntity, bool>> predicate)
        {
            context.Set<TEntity>()
                .Where(predicate).ToList()
                .ForEach(del => context.Set<TEntity>().Remove(del));
        }

        public void Remove(TEntity entity)
        {
            context.Set<TEntity>().Remove(entity);
            context.SaveChanges();
        }

        public void Update(TEntity obj)
        {
            if (obj != null)
            {
                context.Entry(obj).State = EntityState.Detached;
            }
            context.Set<TEntity>().Attach(obj);
            context.Entry(obj).State = EntityState.Modified;
            context.SaveChanges();
        }

        public void UpdateRange(params object[] entities)
        {
            context.UpdateRange(entities);
            context.SaveChanges();
        }
    }
}