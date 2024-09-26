using DailyWarehouseHandling.Domain.Models.Common;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DailyWarehouseHandling.Infrastructure.Infrastructures.Impelementation
{
    public partial class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        #region AsyncMethods

        public async Task DeleteEntityByIdAsync(object id)
        {
            TEntity entity = await GetEntityByIdAsync(id);
            HideProduct(ref entity);
            UpdateEntity(entity);
        }

        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore();
            Dispose(false);
            GC.SuppressFinalize(this);
        }

        public virtual async ValueTask DisposeAsyncCore()
        {
            await _dailyWarehouseHandilngDbContext.DisposeAsync();
        }

        public async Task<bool> EntityExistAsync(Expression<Func<TEntity, bool>> expression)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            return query.Any();
        }

        public async Task<List<TEntity>> GetAllEntitiesAsync()
        {
            return await _dbset.Where(e => e.IsHide == false).ToListAsync();
        }

        public async Task<List<TEntity>> GetAllEntitiesByConditionAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            AddOrderbyToQuery(orderby, ref query);
            AddIncludesToQuery(includes, ref query);
            return await query.ToListAsync();
        }

        public async Task<TEntity> GetEntityByConditionAsync(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            AddIncludesToQuery(includes, ref query);
            return await query.SingleOrDefaultAsync();
        }

        public async Task<TEntity> GetEntityByIdAsync(object id)
        {
            return await _dbset.SingleOrDefaultAsync(e => e.IsHide == false && e.Id == id);
        }

        public async Task InsertEntityAsync(TEntity entity)
        {
            if (string.IsNullOrEmpty(entity.Id))
            {
                entity.Id = Guid.NewGuid().ToString();
                entity.DateCreated = DateTime.Now;
            }
            await _dbset.AddAsync(entity);
        }

        public async Task<bool> SaveChangeAsync()
        {
            try
            {
                if (await _dailyWarehouseHandilngDbContext.SaveChangesAsync() == 1)
                {
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        #endregion
    }
}
