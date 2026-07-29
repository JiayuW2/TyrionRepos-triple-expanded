using System;
using System.Runtime.Serialization;

namespace Tyrion.Core.Business.Exceptions
{
    /// <summary>
    /// Exception thrown when a requested entity is not found.
    /// </summary>
    [Serializable]
    public class NotFoundException : BusinessException
    {
        /// <summary>
        /// Initializes a new instance of the NotFoundException class.
        /// </summary>
        public NotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the NotFoundException class with a message.
        /// </summary>
        /// <param name="message">The error message.</param>
        public NotFoundException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the NotFoundException class with entity type and id.
        /// </summary>
        /// <param name="entityName">The name of the entity type.</param>
        /// <param name="id">The identifier that was not found.</param>
        public NotFoundException(string entityName, object id)
            : base(string.Format("Entity '{0}' with identifier '{1}' was not found.", entityName, id))
        {
        }

        /// <summary>
        /// Initializes a new instance of the NotFoundException class with a message and inner exception.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="innerException">The inner exception.</param>
        public NotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the NotFoundException class with serialization info.
        /// </summary>
        protected NotFoundException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
