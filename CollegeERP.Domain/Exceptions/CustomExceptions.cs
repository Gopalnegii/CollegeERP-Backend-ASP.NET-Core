using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeERP.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message)
        {
        }
    }
    public class AlreadyExistsException : DomainException
    {
        public AlreadyExistsException(string message) : base(message) { }
    }

    // The request conflicts with the current state (e.g. deleting a record that is still in use).
    public class ConflictException : DomainException
    {
        public ConflictException(string message) : base(message) { }
    }

    public class ValidationException : DomainException
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(IDictionary<string, string[]> errors)
            : base("Validation failed")
        {
            Errors = errors;
        }
    }
}
