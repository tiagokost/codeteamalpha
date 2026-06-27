using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Codeteam.Domain.Process.Filter
{
    public class MakerLambdaFilter<T>
    {
        private readonly T objectFilter;
        private Expression<Func<T, bool>> lambda;

        public MakerLambdaFilter(T objectFilter)
        {
            this.objectFilter = objectFilter;
        }

        public Expression<Func<T, bool>> MakerWhereContainsFilter()
        {
            Expression lambda = null;
            
            if (objectFilter == null)
                return null;

            var parameterExpression = Expression.Parameter(typeof(T), "x");

            foreach (var prop in objectFilter.GetType().GetProperties())
            {
                var value = getValue(prop.Name);

                if (value == null || value != null && string.IsNullOrWhiteSpace(value.ToString())) continue;

                //default
                var type = value.GetType();

                //TO-DO
                if (type == typeof(bool)) continue;

                if (type.Name == nameof(Guid) || type.Name == nameof(DateTime))
                {
                    var containsConstructor = type.GetConstructors().Any();
                    try
                    {
                        if (containsConstructor)
                            if (value.ToString() == Activator.CreateInstance(type).ToString())
                            {
                                continue;
                            }
                    }
                    catch (Exception ex)
                    {
                        //TO-DO ADD LOG
                    }
                }

                var property = Expression.Property(parameterExpression, prop.Name);

                var expressionNotNull = Expression.NotEqual(property, Expression.Constant(null));

                var expressionToString = Expression.Call(property, getMethodToString(prop.Name));

                var expression = Expression.Call(expressionToString, getMethodContains(getValue(prop.Name)), createConstant(prop.Name));

                if (lambda != null)
                {
                    var exp = Expression.AndAlso(expressionNotNull, expression);
                    lambda = Expression.AndAlso(lambda, exp);
                }
                else
                {
                    lambda = Expression.AndAlso( expressionNotNull,expression);
                }

            }

            if (lambda == null) return null;
            this.lambda = Expression.Lambda<Func<T, bool>>(lambda, parameterExpression);
            return this.lambda;
        }

        public Func<T,bool> Compile()
        {
            return this.lambda.Compile();
        }




        private System.Reflection.MethodInfo getMethodToString(string propertyName)
        {
            return getValue(propertyName).GetType().GetMethods().FirstOrDefault(m => m.Name == "ToString");
        }

        private System.Reflection.MethodInfo getMethodContains(object value)
        {
            return value.ToString().GetType().GetMethods().FirstOrDefault(m => m.Name == "Contains");
        }

        private ConstantExpression createConstant(string propertyName)
        {
            return Expression.Constant(getValue(propertyName).ToString());
        }

        private object getValue(string propName)
        {
            return objectFilter.GetType().GetProperty(propName).GetValue(objectFilter);
        }

        private IQueryable<T> MakerWhereContainsFilter(IQueryable<T> filter)
        {
            foreach (var prop in objectFilter.GetType().GetProperties())
            {
                var value = prop.GetValue(objectFilter);

                if (value == null) continue;

                //default
                var type = value.GetType();

                //TO-DO
                if (type == typeof(bool)) continue;

                if (type.Name == nameof(Guid) || type.Name == nameof(DateTime))
                {
                    var containsConstructor = type.GetConstructors().Any();
                    try
                    {
                        if (containsConstructor)
                            if (value.ToString() == Activator.CreateInstance(type).ToString())
                            {
                                continue;
                            }
                    }
                    catch (Exception ex)
                    {
                        //TO-DO ADD LOG
                    }
                }

                var filterStr = @$"f => f.{prop.Name} != null && f.{prop.Name}.ToString().Contains(""{value.ToString()}"")";

                var options = ScriptOptions.Default.AddReferences(typeof(T).Assembly);

                Func<T, bool> filterExpression = CSharpScript.EvaluateAsync<Func<T, bool>>(filterStr, options).Result;

                filter = filter.Where(filterExpression).AsQueryable();
            }
            return filter;
        }
    }
}
