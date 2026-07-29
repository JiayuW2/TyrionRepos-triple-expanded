using System;
using System.Collections.Generic;
using Tyrion.Core.Business.Exceptions;
using Tyrion.Core.Business.Interfaces;
using Tyrion.Core.Data.Entities;
using Tyrion.Core.Data.Interfaces;

namespace Tyrion.Core.Business.Services
{
    /// <summary>
    /// Abstract base service implementing common service patterns using IRepository.
    /// </summary>
    /// <typeparam name="T">The entity type, must derive from BaseEntity.</typeparam>
    public abstract class BaseService<T> : IService<T> where T : BaseEntity
    {
        protected readonly IRepository<T> _repository;
        protected readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the BaseService class.
        /// </summary>
        /// <param name="repository">The repository for entity operations.</param>
        /// <param name="unitOfWork">The unit of work for transaction management.</param>
        protected BaseService(IRepository<T> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <inheritdoc />
        public virtual T GetById(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null)
            {
                throw new NotFoundException(typeof(T).Name, id);
            }
            return entity;
        }

        /// <inheritdoc />
        public virtual IEnumerable<T> GetAll()
        {
            return _repository.GetAll();
        }

        /// <inheritdoc />
        public virtual T Create(T entity)
        {
            if (entity == null)
            {
                throw new ValidationException("Entity cannot be null.");
            }

            entity.CreatedDate = DateTime.UtcNow;
            entity.ModifiedDate = DateTime.UtcNow;

            _repository.Add(entity);
            _unitOfWork.SaveChanges();

            return entity;
        }

        /// <inheritdoc />
        public virtual T Update(T entity)
        {
            if (entity == null)
            {
                throw new ValidationException("Entity cannot be null.");
            }

            var existing = _repository.GetById(entity.Id);
            if (existing == null)
            {
                throw new NotFoundException(typeof(T).Name, entity.Id);
            }

            entity.ModifiedDate = DateTime.UtcNow;

            _repository.Update(entity);
            _unitOfWork.SaveChanges();

            return entity;
        }

        /// <inheritdoc />
        public virtual void Delete(int id)
        {
            var entity = _repository.GetById(id);
            if (entity == null)
            {
                throw new NotFoundException(typeof(T).Name, id);
            }

            _repository.Delete(entity);
            _unitOfWork.SaveChanges();
        }
    }
}
