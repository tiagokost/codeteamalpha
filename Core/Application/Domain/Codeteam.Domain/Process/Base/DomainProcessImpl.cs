
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process.Base;
using System;

namespace Codeteam.Domain.Process
{
    public abstract class DomainProcessImpl<T> : DomainProcess where T : DomainObject
    {
        protected DomainObject domainObject;

        protected DomainProcessImpl(DomainObject domainObject)
        {
            this.domainObject = domainObject;
        }

        protected DomainProcessImpl()
        {
        }

        protected virtual void OnExecute() { }
        
        public void Execute()
        {
            try
            {
                OnExecute();
                if (!ProcessResultValidate())
                {
                    throw new DomainException("Process execution error.");
                }

            }
            catch (Exception)
            {
                OnRollBack();
                throw;
            }
        }
        protected virtual void OnRollBack()
        {

        }

        public virtual bool ProcessResultValidate()
        {
            return true;
        }

        public void Rollback()
        {
            OnRollBack();
        }
    }
}
