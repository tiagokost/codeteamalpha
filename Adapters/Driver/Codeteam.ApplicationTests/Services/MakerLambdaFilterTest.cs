using Codeteam.Domain.Entities;
using Codeteam.Domain.Process.Filter;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Codeteam.ApplicationTests.Services
{
    public class MakerLambdaFilterTest
    {
        [Test]
        public void CreateMakerLambdaFilter()
        {

            var listQuerable = new List<Company>()
            {
                new Company("NAME 1"){ Category="FOOD" },
                new Company("NAME 2"),
                new Company("NAME 3"),
                new Company("NAME 4")
            };

            var filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "NAME" });

            var query = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(query.Compile()) , Is.EqualTo( 4));

            filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "4" });

            query = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(query.Compile()), Is.EqualTo( 1));

            filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "2" });
            
            query = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(query.Compile()), Is.EqualTo( 1));

            filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "1", Category="FOOD" });

            query = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(query.Compile()) ,Is.EqualTo( 1));

            filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "2", Category = "FOOD" });

            query = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(query.Compile()), Is.EqualTo( 0));

            filterWhere = new MakerLambdaFilter<Company>(new Company() { Name = "2", Category = "FOOD" });

            var expression = filterWhere.MakerWhereContainsFilter();

            Assert.That(listQuerable.Count(expression.Compile()),Is.EqualTo( 0));
        }


        [Test]
        public void CreateMakerLambdaFilterAnyProperties()
        {

            var listQuerable = new List<Company>()
            {
                new Company("NAME 1"){ Category="FOOD",CorporateName = " " },
                new Company("NAME 2") { Category="FOOD", CorporateName="", NameLegalRepresentative= "TIAGO" },
                new Company("NAME 3"),
                new Company("NAME 4")
            };


            var filterWhere = new MakerLambdaFilter<Company>(new Company() { Category = "FOOD", NameLegalRepresentative="TIAGO", Name = "NAME"});
         
            var expression = filterWhere.MakerWhereContainsFilter();

            var result = listQuerable.Where(expression.Compile())?.ToArray();

            Assert.That(result != null && result.Count() ==1,Is.True);
        }
    }
}
