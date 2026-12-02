using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace PetaPoco
{
    public static class PetaPocoRelationExtensions
    {
        public static List<T> FetchOneToMany<T, T1>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();
            return db.Fetch<T, T1, T>((a, b) => relator.OneToMany(a, b, key), Sql);
        }

        public static List<T> FetchOneToMany<T, T1>(this IDatabase db, Func<T, object> key, Func<T1, object> manyKey, Sql Sql)
        {
            var relator = new Relator();
            return db.Fetch<T, T1, T>((a, b) => relator.OneToMany(a, b, key, manyKey), Sql);
        }

        public static List<T> FetchManyToOne<T, T1>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();
            return db.Fetch<T, T1, T>((a, b) => relator.ManyToOne(a, b, key), Sql);
        }

        public static List<T> FetchManyToOne<T, T1, T2>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();
            return db.Fetch<T, T1, T2, T>((a, b, c) => relator.ManyToOne(a, b, c, key), Sql);
        }

        public static List<T> FetchManyToOne<T, T1, T2, T3>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T>((a, b, c, d) => relator.ManyToOne(a, b, c, d, key), Sql);
        }


        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T>((a, b, c, d, e) => relator.ManyToOne(a, b, c, d, e, key), Sql);
        }

        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4, T5>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T5, T>((a, b, c, d, e, f) => relator.ManyToOne(a, b, c, d, e, f, key), Sql);
        }

        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4, T5, T6>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T5, T6, T>((a, b, c, d, e, f, g) => relator.ManyToOne(a, b, c, d, e, f, g, key), Sql);
        }

        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4, T5, T6, T7>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T5, T6, T7, T>((a, b, c, d, e, f, g, h) => relator.ManyToOne(a, b, c, d, e, f, g, h, key), Sql);
        }


        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4, T5, T6, T7, T8>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T5, T6, T7, T8, T>((a, b, c, d, e, f, g, h, i) => relator.ManyToOne(a, b, c, d, e, f, g, h, i, key), Sql);
        }

        //idu
        public static List<T> FetchManyToOne<T, T1, T2, T3, T4, T5, T6, T7, T8, T9>(this IDatabase db, Func<T, object> key, Sql Sql)
        {
            var relator = new Relator();

            return db.Fetch<T, T1, T2, T3, T4, T5, T6, T7, T8, T9, T>((a, b, c, d, e, f, g, h, i, j) => relator.ManyToOne(a, b, c, d, e, f, g, h, i, j, key), Sql);
        }




        public static List<T> FetchOneToMany<T, T1>(this IDatabase db, Func<T, object> key, string sql, params object[] args)
        {
            return db.FetchOneToMany<T, T1>(key, new Sql(sql, args));
        }

        public static List<T> FetchOneToMany<T, T1>(this IDatabase db, Func<T, object> key, Func<T1, object> manyKey, string sql, params object[] args)
        {
            return db.FetchOneToMany<T, T1>(key, manyKey, new Sql(sql, args));
        }

        public static List<T> FetchManyToOne<T, T1>(this IDatabase db, Func<T, object> key, string sql, params object[] args)
        {
            return db.FetchManyToOne<T, T1>(key, new Sql(sql, args));
        }

        public static List<T> FetchManyToOne<T, T1, T2>(this IDatabase db, Func<T, object> key, string sql, params object[] args)
        {
            return db.FetchManyToOne<T, T1, T2>(key, new Sql(sql, args));
        }

        public static List<T> FetchManyToOne<T, T1, T2, T3>(this IDatabase db, Func<T, object> key, string sql, params object[] args)
        {
            return db.FetchManyToOne<T, T1, T2, T3>(key, new Sql(sql, args));
        }
    }

    public class Relator
    {
        private Dictionary<string, object> existingmanytoone = new Dictionary<string, object>();
        private List<string> properties = new List<string>();
        private PropertyInfo property1, property2, property3, property4, property5, property6, property7, property8, property9, property10;

        public T ManyToOne<T, TSub1>(T main, TSub1 sub, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            sub = GetSub(main, sub, idFunc);
            property1.SetValue(main, sub, null);

            return main;
        }

        public T ManyToOne<T, TSub1, TSub2>(T main, TSub1 sub1, TSub2 sub2, Func<T, object> idFunc)
        {

            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);

            return main;
        }

        public T ManyToOne<T, TSub1, TSub2, TSub3>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);

            return main;
        }

        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);

            return main;
        }

        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);

            return main;
        }



        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5, TSub6>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, TSub6 sub6, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);
            property6 = GetProperty<T, TSub6>(property6);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);
            sub6 = GetSub(main, sub6, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);
            property6.SetValue(main, sub6, null);

            return main;
        }

        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5, TSub6, TSub7>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, TSub6 sub6, TSub7 sub7, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);
            property6 = GetProperty<T, TSub6>(property6);
            property7 = GetProperty<T, TSub7>(property7);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);
            sub6 = GetSub(main, sub6, idFunc);
            sub7 = GetSub(main, sub7, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);
            property6.SetValue(main, sub6, null);
            property7.SetValue(main, sub7, null);

            return main;
        }


        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5, TSub6, TSub7, TSub8>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, TSub6 sub6, TSub7 sub7, TSub8 sub8, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);
            property6 = GetProperty<T, TSub6>(property6);
            property7 = GetProperty<T, TSub7>(property7);
            property8 = GetProperty<T, TSub8>(property8);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);
            sub6 = GetSub(main, sub6, idFunc);
            sub7 = GetSub(main, sub7, idFunc);
            sub8 = GetSub(main, sub8, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);
            property6.SetValue(main, sub6, null);
            property7.SetValue(main, sub7, null);
            property8.SetValue(main, sub8, null);

            return main;
        }

        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5, TSub6, TSub7, TSub8, TSub9>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, TSub6 sub6, TSub7 sub7, TSub8 sub8, TSub9 sub9, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);
            property6 = GetProperty<T, TSub6>(property6);
            property7 = GetProperty<T, TSub7>(property7);
            property8 = GetProperty<T, TSub8>(property8);
            property9 = GetProperty<T, TSub9>(property9);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);
            sub6 = GetSub(main, sub6, idFunc);
            sub7 = GetSub(main, sub7, idFunc);
            sub8 = GetSub(main, sub8, idFunc);
            sub9 = GetSub(main, sub9, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);
            property6.SetValue(main, sub6, null);
            property7.SetValue(main, sub7, null);
            property8.SetValue(main, sub8, null);
            property9.SetValue(main, sub9, null);

            return main;
        }

        //idu
        public T ManyToOne<T, TSub1, TSub2, TSub3, TSub4, TSub5, TSub6, TSub7, TSub8, TSub9, TSub10>(T main, TSub1 sub1, TSub2 sub2, TSub3 sub3, TSub4 sub4, TSub5 sub5, TSub6 sub6, TSub7 sub7, TSub8 sub8, TSub9 sub9, TSub10 sub10, Func<T, object> idFunc)
        {
            property1 = GetProperty<T, TSub1>(property1);
            property2 = GetProperty<T, TSub2>(property2);
            property3 = GetProperty<T, TSub3>(property3);
            property4 = GetProperty<T, TSub4>(property4);
            property5 = GetProperty<T, TSub5>(property5);
            property6 = GetProperty<T, TSub6>(property6);
            property7 = GetProperty<T, TSub7>(property7);
            property8 = GetProperty<T, TSub8>(property8);
            property9 = GetProperty<T, TSub9>(property9);
            property10 = GetProperty<T, TSub10>(property10);

            sub1 = GetSub(main, sub1, idFunc);
            sub2 = GetSub(main, sub2, idFunc);
            sub3 = GetSub(main, sub3, idFunc);
            sub4 = GetSub(main, sub4, idFunc);
            sub5 = GetSub(main, sub5, idFunc);
            sub6 = GetSub(main, sub6, idFunc);
            sub7 = GetSub(main, sub7, idFunc);
            sub8 = GetSub(main, sub8, idFunc);
            sub9 = GetSub(main, sub9, idFunc);
            sub10 = GetSub(main, sub10, idFunc);

            property1.SetValue(main, sub1, null);
            property2.SetValue(main, sub2, null);
            property3.SetValue(main, sub3, null);
            property4.SetValue(main, sub4, null);
            property5.SetValue(main, sub5, null);
            property6.SetValue(main, sub6, null);
            property7.SetValue(main, sub7, null);
            property8.SetValue(main, sub8, null);
            property9.SetValue(main, sub9, null);
            property10.SetValue(main, sub10, null);

            return main;
        }


        private PropertyInfo GetProperty<T, TSub>(PropertyInfo property)
        {
            if (property == null)
            {
                property = typeof(T).GetProperties()
                    .Where(x => typeof(TSub) == x.PropertyType && !properties.Contains(x.Name))
                    .FirstOrDefault();

                if (property == null)
                    ThrowPropertyNotFoundException<T, TSub>();

                properties.Add(property.Name);
            }

            return property;
        }

        private TSub GetSub<T, TSub>(T main, TSub sub, Func<T, object> idFunc)
        {
            object existing;
            if (existingmanytoone.TryGetValue(idFunc(main) + typeof(TSub).Name, out existing))
                sub = (TSub)existing;
            else
                existingmanytoone.Add(idFunc(main) + typeof(TSub).Name, sub);
            return sub;
        }

        public T OneToMany<T, TSub>(T main, TSub sub, Func<T, object> idFunc)
        {
            return OneToMany(main, sub, idFunc, null);
        }

        private static object GetDefault(Type type)
        {
            if (type.IsValueType)
            {
                return Activator.CreateInstance(type);
            }

            return null;
        }

        private object onetomanycurrent;
        public T OneToMany<T, TSub>(T main, TSub sub, Func<T, object> idFunc, Func<TSub, object> subIdFunc)
        {
            if (main == null)
                return (T)onetomanycurrent;

            if (property1 == null)
            {
                property1 = typeof(T).GetProperties().Where(x => typeof(ICollection<TSub>).IsAssignableFrom(x.PropertyType)).FirstOrDefault();
                if (property1 == null)
                    ThrowPropertyNotFoundException<T, ICollection<TSub>>();
            }

            if (onetomanycurrent != null && idFunc((T)onetomanycurrent).Equals(idFunc(main)))
            {
                ((ICollection<TSub>)property1.GetValue((T)onetomanycurrent, null)).Add(sub);
                return default(T);
            }

            var prev = (T)onetomanycurrent;
            onetomanycurrent = main;

            bool nullMany = subIdFunc != null && subIdFunc(sub).Equals(GetDefault(subIdFunc(sub).GetType()));
            property1.SetValue((T)onetomanycurrent, nullMany ? new List<TSub>() : new List<TSub> { sub }, null);

            return prev;
        }

        private static void ThrowPropertyNotFoundException<T, TSub1>()
        {
            throw new Exception(string.Format("No Property of type {0} found on object of type: {1}", typeof(TSub1).Name, typeof(T).Name));
        }
    }
}