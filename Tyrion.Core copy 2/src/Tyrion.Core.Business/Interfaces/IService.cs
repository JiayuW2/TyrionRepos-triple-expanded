using System.Collections.Generic;
using Tyrion.Core.Data.Entities;

namespace Tyrion.Core.Business.Interfaces
{
    /// <summary>
    /// Generic service interface providing business-level CRUD operations.
    /// </summary>
    /// <typeparam name="T">The entity type, must derive from BaseEntity.</typeparam>
    public interface IService<T> where T : BaseEntity
    {
        /// <summary>
        /// Gets an entity by its unique identifier.
        /// </summary>
        /// <param name="id">The entity identifier.</param>
        /// <returns>The entity if found.</returns>
        T GetById(int id);

        /// <summary>
        /// Gets all entities.
        /// </summary>
        /// <returns>A collection of all entities.</returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Creates a new entity.
        /// </summary>
        /// <param name="entity">The entity to create.</param>
        /// <returns>The created entity.</returns>
        T Create(T entity);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>The updated entity.</returns>
        T Update(T entity);

        /// <summary>
        /// Deletes an entity by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to delete.</param>
        void Delete(int id);
    }
}
