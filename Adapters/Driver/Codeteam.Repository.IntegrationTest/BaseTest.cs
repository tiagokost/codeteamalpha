using Codeteam.Domain.Repositories;
using Codeteam.Repository.EntityFramework;
using NUnit.Framework;

namespace Codeteam.Repository.IntegrationTests
{
    public class BaseTest
    {
        protected TenantRepository tenantRepository;
        protected ContractHistoryRepository contractHistoryRepository;
        private DbContextEf context;
        [SetUp]
        public void Setup()
        {
            this.context = new DbContextEf();
        }
    }
}
