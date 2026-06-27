using NHibernate;
using NHibernate.Cfg;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Dialect;
using NHibernate.Mapping.ByCode;

namespace Codeteam.Repository.NHibernate
{
    public class SessionBuilder
    {
        private readonly ISession session;

        public SessionBuilder(string connectionString, bool recreateSchema = false)
        {
            var mapper = new ModelMapper();
            mapper.AddMappings(typeof(NHibernateExtensions).Assembly.ExportedTypes);
            HbmMapping entityMapping = mapper.CompileMappingForAllExplicitlyAddedEntities();

            var configuration = new Configuration();
            configuration.DataBaseIntegration(c =>
            {
                c.Dialect<SQLiteDialect>();
                c.ConnectionString = connectionString;

                c.KeywordsAutoImport = Hbm2DDLKeyWords.AutoQuote;
                if (recreateSchema)
                    c.SchemaAction = SchemaAutoAction.Recreate;
                else c.SchemaAction = SchemaAutoAction.Validate;
                c.LogFormattedSql = true;
                c.LogSqlInConsole = true;
            });
            configuration.AddMapping(entityMapping);

            this.session = configuration.BuildSessionFactory().OpenSession();
        }
        public ISession GetSession()
        {
            return this.session;

        }
    }
}
