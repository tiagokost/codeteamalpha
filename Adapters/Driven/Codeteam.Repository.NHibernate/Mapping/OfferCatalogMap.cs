using Codeteam.Domain.Entities;
using NHibernate.Mapping.ByCode.Conformist;
using NHibernate;
using NHibernate.Mapping.ByCode;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class OfferCatalogMap : ClassMapping<OfferCatalog>
    {

        /*
         * CREATE TABLE OFFER_CATALOG (
    OFCG_CD_ID      BLOB          PRIMARY KEY
                                  UNIQUE,
    OFCG_NM_CATALOG VARCHAR (300),
    TANT_CD_ID      BLOB          REFERENCES TENANT (TANT_CD_ID) ON DELETE NO ACTION
                                                                 ON UPDATE NO ACTION
);

         */
        public OfferCatalogMap()
        {
            Id(x => x.OfferCatalogId, x =>
            {
                x.Type(NHibernateUtil.Guid);
                x.Column("OFCG_CD_ID");
            });

            Property(b => b.CatalogName, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(false);
                x.Column("OFCG_NM_CATALOG");
            });

            ManyToOne(b => b.Tenant,
              x =>
              {
                  x.Cascade(Cascade.None);
                  x.NotNullable(true);
                  x.Column("TANT_CD_ID");
              });

            Table("OFFER_CATALOG");
        }

    }
}
