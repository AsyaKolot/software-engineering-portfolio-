using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace GtdAnalytics.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        List<T> Find(Expression<Func<T, bool>> predicate);
        T? GetById(object id);
        void Add(T entity);
        void Update(T entity);
        void Delete(object id);
        bool Exists(Expression<Func<T, bool>> predicate);
    }
}