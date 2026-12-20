using System;
using System.Collections.Generic;
using System.Text;

namespace Domen.Interfejsi
{
    public interface IRepository<T>where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        void Add(T entity);
        void Remove(T entity);
    }
}
