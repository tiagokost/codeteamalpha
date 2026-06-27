using Codeteam.Domain.Entities;
using NHibernate;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class CompanyMap : ClassMapping<Company>
    {

        /*
         * 
PRAGMA foreign_keys = 0;

CREATE TABLE sqlitestudio_temp_table AS SELECT *
                                          FROM COMPANY;

DROP TABLE COMPANY;

CREATE TABLE COMPANY (
    CPNY_COD_ID         BLOB        NOT NULL,
    CPNY_NM_CORPORATE   TEXT,
    CPNY_NM_NAME        TEXT        NOT NULL,
    CPNY_NM_LEGALREP    TEXT,
    CPNY_TX_DOCLEGALREP TEXT,
    CPNY_BL_ACTIVE      INTEGER     NOT NULL,
    CPNY_DT_ALTERDATE   TEXT,
    CATP_NM_COD         STRING (50) REFERENCES COMPANY (CPNY_COD_ID),
    PRIMARY KEY (
        CPNY_COD_ID
    )
);

INSERT INTO COMPANY (
                        CPNY_COD_ID,
                        CPNY_NM_CORPORATE,
                        CPNY_NM_NAME,
                        CPNY_NM_LEGALREP,
                        CPNY_TX_DOCLEGALREP,
                        CPNY_BL_ACTIVE,
                        CPNY_DT_ALTERDATE,
                        CATP_NM_COD
                    )
                    SELECT CPNY_COD_ID,
                           CPNY_NM_CORPORATE,
                           CPNY_NM_NAME,
                           CPNY_NM_LEGALREP,
                           CPNY_TX_DOCLEGALREP,
                           CPNY_BL_ACTIVE,
                           CPNY_DT_ALTERDATE,
                           CATP_NM_COD
                      FROM sqlitestudio_temp_table;

DROP TABLE sqlitestudio_temp_table;

PRAGMA foreign_keys = 1;



         */

        public CompanyMap()
        {
            Id(x => x.CompanyId, x =>
            {
                x.Type(NHibernateUtil.Guid);
                x.Column("CPNY_CD_ID");
            });

            Property(b => b.Name, x =>
            {
                x.Length(200);
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Column("CPNY_NM_NAME");
            });

            Property(b => b.Active, x =>
            {
                x.Type(NHibernateUtil.Boolean);
                x.NotNullable(true);
                x.Column("CPNY_BL_ACTIVE");

            });

            Property(b => b.AlterDate, x =>
            {
                x.Type(NHibernateUtil.DateTime);
                x.NotNullable(false);
                x.Column("CPNY_DT_ALTERDATE");

            });

            Property(b => b.NameLegalRepresentative, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(false);
                x.Column("CPNY_NM_LEGALREP");

            });

            Property(b => b.DocumentoLegalRepresentative, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(false);
                x.Column("CPNY_TX_DOCLEGALREP");

            });

            Property(b => b.CorporateName, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(false);
                x.Column("CPNY_NM_CORPORATE");

            });

            ManyToOne(b => b.Type,
                x =>
                {
                    x.Cascade(Cascade.None);
                    x.NotNullable(true);
                    x.Column("CATP_NM_COD");
                });
            ManyToOne(b => b.Category,
                x =>
                {
                    x.Cascade(Cascade.None);
                    x.NotNullable(false);
                    x.Column("CTCN_CD_CATEGORY");
                });

            Table("COMPANY");
        }

    }
}
