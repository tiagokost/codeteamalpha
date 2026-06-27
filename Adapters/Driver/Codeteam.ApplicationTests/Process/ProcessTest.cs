using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using NUnit.Framework;
using System.Diagnostics;

namespace Codeteam.ApplicationTests.Process
{
    public class ProcessTest
    {
        private class AnyProcess : DomainProcessImpl<DomainObject>
        {
            private string resultProcess;

            public AnyProcess(DomainObject domainObject) : base(domainObject)
            {
                this.resultProcess = null;
            }

            protected override void OnExecute()
            {
                this.resultProcess = "Process executed successfully!";
                Debug.WriteLine("Starting process...");
                if (domainObject == null)
                    this.resultProcess = null;
            }

            protected override void OnRollBack()
            {
                Debug.WriteLine("Process execution error... rollback");
                throw new DomainException();
            }

            public override bool ProcessResultValidate()
            {
                return this.resultProcess != null;
            }
        }
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void ProcessExecutionValidate()
        {
            var anyProcess = new AnyProcess(null);

            Assert.Throws<DomainException>(() => anyProcess.Execute());
        }
    }
}
