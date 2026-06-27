using Codeteam.Domain.Entities;
using NHibernate;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class TenantMap : ClassMapping<Tenant>
    {

        /*
         * CREATE TABLE TENANT (
    TANT_COD_ID      BLOB        PRIMARY KEY
                                 UNIQUE
                                 NOT NULL,
    TANT_NM_TENANT   STRING      NOT NULL
                                 UNIQUE,
    TANT_CD_DOCUMENT STRING (14) UNIQUE,
    TANT_BL_ACTIVE   BOOLEAN     NOT NULL
);
         */
        public TenantMap()
        {
            Id(x => x.TenantId, x =>
            {
                x.Type(NHibernateUtil.Guid);
                x.Column("TANT_CD_ID");
            });

            Property(b => b.Name, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(false);
                x.Column("TANT_NM_TENANT");
            });

            Property(b => b.Document, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Length(14);
                x.Column("TANT_CD_DOCUMENT");
            });
          
            Property(b => b.Active, x =>
            {
                x.Type(NHibernateUtil.Boolean);
                x.NotNullable(true);
                x.Column("TANT_BL_ACTIVE");
            });

            //Bag(x => x.History,map=>
            //{
            //    map.Table("CONTRACT_HISTORY");
            //    map.Key(x=>x.Column("ContractId"));
            //}); 

            Bag(x => x.History, cm => cm.Inverse(true), r => {
                r.OneToMany();
            });

            Table("TENANT");
        }
    }
}
