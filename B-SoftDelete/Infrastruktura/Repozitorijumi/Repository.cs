using Application.Interfejsi;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastruktura.Repozitorijumi
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly FitnesContext context;
        public Repository(FitnesContext context)
        {
            this.context = context;
        }
        public void Add(T entity) => context.Set<T>().Add(entity);

        public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) 
            => await context.Set<T>().FindAsync(new object[] { id }, ct);

        public void Remove(T entity) => context.Set<T>().Remove(entity);
    }
}
