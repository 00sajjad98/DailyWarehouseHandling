using DailyWarehouseHandling.Domain.Models.Common;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using DailyWarehouseHandling.Infrastructure.DbContext;

namespace DailyWarehouseHandling.Infrastructure.Infrastructures.Impelementation
{
    public partial class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        #region Constructor

        private readonly DailyWarehouseHandilngDbContext _dailyWarehouseHandilngDbContext;
        private readonly DbSet<TEntity> _dbset;
        public GenericRepository(DailyWarehouseHandilngDbContext dailyWarehouseHandilngDbContext)
        {
            _dailyWarehouseHandilngDbContext = dailyWarehouseHandilngDbContext;
            _dbset = _dailyWarehouseHandilngDbContext.Set<TEntity>();
        }

        #endregion

        #region NormalMethods

        public List<TEntity> GetAllEntities() => _dbset.Where(e => e.IsHide == false).ToList();
        public IQueryable<TEntity> getEntitiesQueryable()
        {
            return _dbset.AsQueryable();
        }

        public List<TEntity> GetAllEntitiesByCondition(Expression<Func<TEntity, bool>> expression = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            AddOrderbyToQuery(orderby, ref query);
            AddIncludesToQuery(includes, ref query);
            return query.ToList();
        }

        public TEntity GetEntityByCondition(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();

            AddConditionToQuery(expression, ref query);

            AddIncludesToQuery(includes, ref query);

            return query.SingleOrDefault();
        }

        public TEntity GetEntityById(object id)
        {
            return _dbset.Find(id);
        }

        public void InsertEntity(TEntity entity)
        {
            if (string.IsNullOrEmpty(entity.Id))
            {
                entity.Id = Guid.NewGuid().ToString();
                entity.DateCreated = DateTime.Now;
            }
            _dbset.Add(entity);
        }

        public void UpdateEntity(TEntity entity)
        {
            entity.DateModified = DateTime.Now;
            _dbset.Update(entity);
        }

        public void DeleteEntity(TEntity entity)
        {
            //HideProduct(ref entity);
            //UpdateEntity(entity);
            _dbset.Remove(entity);
        }

        public void DeleteEntityById(object id)
        {
            TEntity entity = GetEntityById(id);
            DeleteEntity(entity);
        }

        public void DeleteEntityByCondition(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            AddIncludesToQuery(includes, ref query);

            List<TEntity> entitie = query.ToList();
            HideProducts(ref entitie);
        }

        public bool EntityExists(Expression<Func<TEntity, bool>> expression = null, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbset.AsQueryable();
            AddConditionToQuery(expression, ref query);
            AddIncludesToQuery(includes, ref query);
            return query.Any();
        }

        private bool _dispose = false;
        protected void Dispose(bool disposed)
        {
            if (!_dispose && disposed)
            {
                _dailyWarehouseHandilngDbContext.Dispose();
            }
            _dispose = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Utilities

        private void HideProduct(ref TEntity entity)
        {
            entity.IsHide = true;
            entity.DateOfHiding = DateTime.Now;
        }

        private void HideProducts(ref List<TEntity> entities)
        {
            foreach (TEntity entity in entities)
            {
                entity.DateOfHiding = DateTime.Now;
                entity.IsHide = true;
            }
        }

        private void AddConditionToQuery(Expression<Func<TEntity, bool>> expression, ref IQueryable<TEntity> query)
        {
            if (expression is not null)
            {
                query = query.Where(expression);
            }
        }

        private void AddOrderbyToQuery(Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby, ref IQueryable<TEntity> query)
        {
            if (orderby is not null)
            {
                query = orderby(query);
            }
        }

        private void AddIncludesToQuery(Expression<Func<TEntity, object>>[] includes, ref IQueryable<TEntity> qurey)
        {
            if (includes is not null && includes.Any())
            {
                foreach (var include in includes)
                {
                    qurey = qurey.Include(include);
                }
            }
        }

        public bool SaveChange()
        {
            if (_dailyWarehouseHandilngDbContext.SaveChanges() == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public IQueryable<TEntity> GetAllQueryable()
        {
            return _dbset.AsQueryable();
        }

        #endregion
    }
}
