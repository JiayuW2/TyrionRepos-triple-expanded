using System.Collections.Generic;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Core.Data.Interfaces
{
    /// <summary>
    /// Generic repository interface providing basic CRUD operations for entities.
    /// </summary>
    /// <typeparam name="T">The entity type, must derive from BaseEntity.</typeparam>
    public interface IRepository<T> where T : BaseEntity
    {
        /// <summary>
        /// Gets an entity by its unique identifier.
        /// </summary>
        /// <param name="id">The entity identifier.</param>
        /// <returns>The entity if found; otherwise null.</returns>
        T GetById(int id);

        /// <summary>
        /// Gets all entities of this type.
        /// </summary>
        /// <returns>A collection of all entities.</returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Adds a new entity to the repository.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        void Add(T entity);

        /// <summary>
        /// Updates an existing entity in the repository.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(T entity);

        /// <summary>
        /// Deletes an entity from the repository.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        void Delete(T entity);
    }
}
