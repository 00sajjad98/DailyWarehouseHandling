using DailyWarehouseHandling.Domain.Models.Common;
using System.Linq.Expressions;

namespace DailyWarehouseHandling.Infrastructure.Infrastructures.Interface
{
    public partial interface IGenericRepository<TEntity> : IDisposable, IAsyncDisposable where TEntity : BaseEntity
    {
        #region AsyncMethods

        Task<List<TEntity>> GetAllEntitiesAsync();
        Task<List<TEntity>> GetAllEntitiesByConditionAsync(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes);
        Task<TEntity> GetEntityByIdAsync(object id);
        Task<TEntity> GetEntityByConditionAsync(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes);

        Task InsertEntityAsync(TEntity entity);
        Task DeleteEntityByIdAsync(object id);

        Task<bool> EntityExistAsync(Expression<Func<TEntity, bool>> expression);

        Task<bool> SaveChangeAsync();
        #endregion
    }
}
