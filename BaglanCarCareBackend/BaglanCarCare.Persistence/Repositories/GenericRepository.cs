using BaglanCarCare.Application.Interfaces.Repositories;
using BaglanCarCare.Domain.Common;
using BaglanCarCare.Domain.Entities;
using BaglanCarCare.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
namespace BaglanCarCare.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly BaglanCarCareDbContext _ctx;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(BaglanCarCareDbContext c)
        {
            _ctx = c;
            _dbSet = _ctx.Set<T>();
        }

        public async Task<T> AddAsync(T e) { await _dbSet.AddAsync(e); await _ctx.SaveChangesAsync(); return e; }
        public async Task UpdateAsync(T e) { _dbSet.Update(e); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(T e)
        {
            _dbSet.Remove(e);
            await _ctx.SaveChangesAsync();
        }
        public async Task<List<T>> GetAllAsync()
        {
            if (typeof(T) == typeof(ServiceTransaction))
            {
                return await _dbSet
                    .Include("Vehicle")
                    .Include("Vehicle.Customer")
                    .Include("Personnels")
                    .Include("ServiceDefinition")
                    .Include("TransactionItems")
                    .ToListAsync();
            }

            return await _dbSet.ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id) { return await _dbSet.FindAsync(id); }
        public async Task<List<T>> GetAsync(Expression<Func<T, bool>> p) { return await _dbSet.Where(x => !x.IsDeleted).Where(p).ToListAsync(); }
    }
}