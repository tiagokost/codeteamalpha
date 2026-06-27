using Codeteam.Domain.Entities;
using NHibernate;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class CompanyAssociationTypeMap : ClassMapping<CompanyAssociationType>
    {
        /*
         * 
         *PRAGMA foreign_keys = 0;

CREATE TABLE sqlitestudio_temp_table AS SELECT *
                                          FROM TP_ASSOC_COMPANY;

DROP TABLE TP_ASSOC_COMPANY;

CREATE TABLE TP_ASSOC_COMPANY (
    CATP_NM_COD    STRING  PRIMARY KEY
                           UNIQUE,
    CATP_BL_ACTIVE BOOLEAN
);

INSERT INTO TP_ASSOC_COMPANY (
                                 CATP_NM_COD
                             )
                             SELECT CATP_NM_COD
                               FROM sqlitestudio_temp_table;

DROP TABLE sqlitestudio_temp_table;

PRAGMA foreign_keys = 1;

         
*/
        public CompanyAssociationTypeMap()
        {
            Id(x => x.Description, x =>
            {
                x.Type(NHibernateUtil.String);
                x.Column("CATP_NM_COD");
            });

            Property(b => b.Active, x =>
            {
                x.Type(NHibernateUtil.Boolean);
                x.NotNullable(false);
                x.Column("CATP_BL_ACTIVE");

            });

            Table("TP_ASSOC_COMPANY");
        }

    }
}
