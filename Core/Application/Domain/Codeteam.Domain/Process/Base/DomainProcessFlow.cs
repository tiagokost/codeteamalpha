using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process.Base;
using System;
using System.Collections.Generic;

namespace Codeteam.Domain.Process
{
    public class DomainProcessFlow<T> where T : DomainObject
    {
        private readonly List<DomainProcess> processCollection;
        private readonly List<Action<object>> onSuccessCollection;
        private readonly List<DomainProcess> onSuccessProcessCollection;
        private readonly List<Action<Exception>> onErrorCollection;

        public DomainProcessFlow()
        {
            processCollection = new List<DomainProcess>();
            this.onSuccessCollection = new List<Action<object>>();
            this.onSuccessProcessCollection = new List<DomainProcess>();
            this.onErrorCollection = new List<Action<Exception>>();
        }

        public virtual DomainProcessFlow<T> RegisterProcess(DomainProcessImpl<T> domainProcess)
        {
            this.processCollection.Add(domainProcess);
            return this;
        }

        public DomainProcessFlow<T> OnSuccess(DomainProcess process)
        {
            onSuccessProcessCollection.Add(process);
            return this;
        }

        public DomainProcessFlow<T> OnSuccess(Action<object> action)
        {
            this.onSuccessCollection.Add(action);
            return this;
        }

        public DomainProcessFlow<T> OnError(Action<Exception> action)
        {
            this.onErrorCollection.Add(action);
            return this;
        }

        public void Execute()
        {       
            try
            {
                processCollection?.ForEach(process => process.Execute());

                onSuccessCollection?.ForEach(success=>success(null));

                onSuccessProcessCollection?.ForEach(e => e.Execute());
            }
            catch(DomainException ex)
            {
                onErrorCollection?.ForEach(error => error(ex));
                throw;
            }
            catch (Exception ex)
            {
                onErrorCollection?.ForEach(error => error(ex));
                throw;
            }
        }

    }
}
