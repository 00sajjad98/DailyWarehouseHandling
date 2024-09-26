using DailyWarehouseHandling.Domain.Models.Common;
using System.Linq.Expressions;

namespace DailyWarehouseHandling.Infrastructure.Infrastructures.Interface
{
    public partial interface IGenericRepository<TEntity> : IDisposable, IAsyncDisposable where TEntity : BaseEntity
    {
        #region Methods

        List<TEntity> GetAllEntities();
        IQueryable<TEntity> getEntitiesQueryable();
        List<TEntity> GetAllEntitiesByCondition(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes);
        TEntity GetEntityById(object id);
        TEntity GetEntityByCondition(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes);

        void InsertEntity(TEntity entity);
        void UpdateEntity(TEntity entity);
        void DeleteEntity(TEntity entity);
        void DeleteEntityById(object id);
        void DeleteEntityByCondition(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes);

        bool EntityExists(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes);

        bool SaveChange();

        #endregion
    }
}
