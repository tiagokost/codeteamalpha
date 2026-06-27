using Codeteam.Domain.Entities;
using NUnit.Framework;
using System;
using Codeteam.Repository.IntegrationTests;

namespace Codeteam.Repository.IntegrationTest
{
    public class TenantRepositoryTest : BaseTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [TearDown]public void Dispose()
        {

        }

        [Test]
        public void CreateNewTenant()
        {
            var tenant = new Tenant("New Tenant company");
            tenant.Active = true;
            tenant.Document = "10465560566";
            tenant.TenantId = Guid.NewGuid();
            tenantRepository.Insert(tenant);
            Assert.That(tenantRepository.SelectFirst(t => t.TenantId == tenant.TenantId),Is.Not.Null);
            tenantRepository.Delete(tenant);
        }

        [Test]
        public void CreateNewTenantContract()
        {
            var tenant = new Tenant("New Tenant company");
            tenant.Active = true;
            tenant.Document = "10465560566";
            tenant.TenantId = Guid.NewGuid();

            var contract = new ContractHistory();
            contract.ContractId = Guid.NewGuid();
            contract.Active = true;
            contract.AlterDate = DateTime.Now;
            contract.DateCreateHistory = DateTime.Now;
            contract.InfoHistory = "New Contract";
            contract.State = ContractState.Active;
            contract.Tenant = tenant;
            contractHistoryRepository.Insert(contract);
            var history = contractHistoryRepository.SelectFirst(c=>c.ContractId == contract.ContractId);
            Assert.That(history,Is.Not.Null);
            Assert.That(history.InfoHistory, Is.EqualTo( "New Contract"));

            contractHistoryRepository.Delete(contract);
            tenantRepository.Delete(tenant);

        }

    }
}