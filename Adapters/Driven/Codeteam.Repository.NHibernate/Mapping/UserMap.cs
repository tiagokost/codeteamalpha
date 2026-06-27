using Codeteam.Domain.Security;
using NHibernate;
using NHibernate.Mapping.ByCode.Conformist;

namespace Codeteam.Repository.NHibernate.Mapping
{
    public class UserMap : ClassMapping<User>
    {
        /*
PRAGMA foreign_keys = 0;

CREATE TABLE sqlitestudio_temp_table AS SELECT *
                                          FROM USER;

DROP TABLE USER;

CREATE TABLE USER (
    USER_CD_LOGIN    STRING  PRIMARY KEY
                             UNIQUE
                             NOT NULL,
    USER_NM_USER     STRING  NOT NULL,
    USER_TX_EMAIL    STRING  UNIQUE
                             NOT NULL,
    TANT_BL_ACTIVE   BOOLEAN NOT NULL,
    USER_NR_PHONE    STRING,
    USER_TX_PASSWORD STRING  NOT NULL
);

INSERT INTO USER (
                     USER_CD_LOGIN,
                     USER_NM_USER,
                     USER_TX_EMAIL,
                     TANT_BL_ACTIVE
                 )
                 SELECT USER_CD_LOGIN,
                        USER_NM_USER,
                        USER_TX_EMAIL,
                        TANT_BL_ACTIVE
                   FROM sqlitestudio_temp_table;

DROP TABLE sqlitestudio_temp_table;

PRAGMA foreign_keys = 1;

        */
        public UserMap()
        {
            Id(x => x.Login, x =>
            {
                x.Type(NHibernateUtil.String);
                x.Column("USER_CD_LOGIN");
            });

            Property(b => b.Name, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Column("USER_NM_USER");
            });

            Property(b => b.Email, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Length(14);
                x.Column("USER_TX_EMAIL");
            });

            Property(b => b.Active, x =>
            {
                x.Type(NHibernateUtil.Boolean);
                x.NotNullable(true);
                x.Column("USER_BL_ACTIVE");
            });

            Property(b => b.Phone, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Column("USER_NR_PHONE");
            });
            Property(b => b.Password, x =>
            {
                x.Type(NHibernateUtil.String);
                x.NotNullable(true);
                x.Column("USER_TX_PASSWORD");
            });

            Table("USER");
        }
    }
}
