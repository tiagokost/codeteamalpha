using Codeteam.Domain.Entities;
using NHibernate;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class ContractHistoryMap : ClassMapping<ContractHistory>
    {
        public ContractHistoryMap()
        {
            Id(x => x.ContractId, x =>
            {
                x.Type(NHibernateUtil.Guid);
                x.Column("CTHY_CD_ID");
            });

            Property(b => b.Active, x =>
            {
                x.Type(NHibernateUtil.Boolean);
                x.NotNullable(true);
                x.Column("CTHY_BL_ACTIVE");
            });

            ManyToOne<Tenant>(x => x.Tenant, map =>
            {
                map.ForeignKey("FK_CNTHIST_TANT");
                map.Column(o => o.Name("TANT_CD_ID"));
            });



            Table("CONTRACT_HISTORY");
        }
    }
}
