using Codeteam.Domain.Entities;
using NHibernate;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class CompanyCategoryMap : ClassMapping<CompanyCategory>
    {
    
        public CompanyCategoryMap()
        {
            Id(x => x.Name, x =>
            {
                x.Type(NHibernateUtil.String);
                x.Column("CTCN_CD_CATEGORY");
            });


            Table("TP_CATEGORY_COMPANY");
        }

    }
}
