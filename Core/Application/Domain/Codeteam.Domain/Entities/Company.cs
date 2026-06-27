using System;
using System.Collections.Generic;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using Codeteam.Domain.Services.Base;

namespace Codeteam.Domain.Entities
{
    public class Company : DomainObject
    {
        public Company()
        {
        }

        public Company(string name)
        {
            Name = name;
        }

        public virtual Guid CompanyId { get; set; }
        public virtual CompanyAssociationType Type { get; set; }
        public virtual string CorporateName { get; set; }
        public virtual string Name { get; set; }
        public virtual string NameLegalRepresentative { get; set; }
        public virtual string DocumentoLegalRepresentative { get; set; }
        
        public virtual CompanyAddress CompanyAddress { get; set; }

        public virtual CompanyCategory Category { get; set; }
        public override bool Equals(object obj)
        {
            return obj is Company company &&
                   CompanyId.Equals(company.CompanyId);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId);
        }

        public override void Validate()
        {
            var validation = new List<ValidationMessage>();
            
            if (Validation.RegexValidation.ContainsSpecialChar(Name))
                validation.Add("Company name is required.");
            if (string.IsNullOrEmpty(CorporateName))
                validation.Add("Corporate Name is required.");
            if (string.IsNullOrEmpty(CorporateName))
                validation.Add("Legal Representant is required.");
            if (string.IsNullOrEmpty(CorporateName))
                validation.Add("Document of Legal Representant is required.");
            if (Type == null)
                validation.Add("Company Type is required.");

            base.Validate(validation);

            if (validation.Count > 0)
                throw new DomainException("Object is not valid.", base.GetValidation());

        }

    }
}
