using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace LP.CMS.UI
{
	public static class DC<T> where T : class
	{
		private static ContentManagementEntities DataContext { get { return RequestDBContext.DBContext; } }
		private static IDbSet<T> dbset { get { return DataContext.Set<T>(); } }

		public static bool Exists(Expression<Func<T, bool>> predicate)
		{
			return dbset.Count(predicate) > 0;
		}

		public static int Count(Expression<Func<T, bool>> predicate)
		{
			return dbset.Count(predicate);
		}

		public static IQueryable<T> Query(Expression<Func<T, bool>> where = null)
		{
			if (where == null) return dbset;
			return dbset.Where(where);
		}

		public static T GetByID(Expression<Func<T, bool>> where)
		{
			return dbset.Where(where).FirstOrDefault();
		}

		public static IQueryable<H> ExecuteSqlQuery<H>(string SqlQuery)
		{
			return DataContext.Database.SqlQuery<H>(SqlQuery).AsQueryable();
		}

		//-----------------------------------------------------------------------------------------
		public static void Insert(T entity, out CMSError error)
		{
			error = null;
			try
			{
				dbset.Add(entity);
				DataContext.SaveChanges();
				DataContext.Entry(entity).Reload();
			}
			catch (Exception ex) { error = CMSError.GetInsertError(ex); }
		}

		public static void InsertRange(IEnumerable<T> list, out CMSError error)
		{
			error = null;
			try
			{
				DataContext.Set<T>().AddRange(list);
				DataContext.SaveChanges();
			}
			catch (Exception ex) { error = CMSError.GetInsertError(ex); }
		}

		public static void Update(T entity, out CMSError error)
		{
			error = null;
			T originalEntity = (T)DataContext.Entry(entity).OriginalValues.ToObject();
			try
			{
				DataContext.Entry(entity).CurrentValues.SetValues(entity);
				DataContext.SaveChanges();
				DataContext.Entry(entity).Reload();
			}
			catch (Exception ex) { error = CMSError.GetUpdateError(ex); }
		}

		public static void Delete(T entity, out CMSError error)
		{
			error = null;
			//T originalEntity = (T)DataContext.Entry(entity).OriginalValues.ToObject();
			try
			{
				dbset.Remove(entity);
				DataContext.SaveChanges();
			}
			catch (Exception ex) { error = CMSError.GetDeleteError(ex); }
		}

		public static void DeleteRange(IEnumerable<T> list, out CMSError error)
		{
			error = null;
			try
			{
				DataContext.Set<T>().RemoveRange(list);
				DataContext.SaveChanges();
			}
			catch (Exception ex) { error = CMSError.GetDeleteError(ex); }
		}

		public static void UpdateGrid(T entity, out CMSError error)
		{
			error = null;
			try
			{
				DataContext.Entry(entity).CurrentValues.SetValues(entity);
				DataContext.SaveChanges();
				DataContext.Entry(entity).Reload();
			}
			catch (Exception ex) { error = CMSError.GetUpdateError(ex); }
		}

		public static void DeleteGrid(T entity, out CMSError error)
		{
			error = null;
			try
			{
				dbset.Remove(entity);
				DataContext.SaveChanges();
			}
			catch (Exception ex) { error = CMSError.GetDeleteError(ex); }
		}

		//System insert/update/delete--------------------------------------------------------------
		public static string SystemDelete(T entity)
		{
			CMSError error = null;
			try { dbset.Remove(entity); DataContext.SaveChanges(); }
			catch (Exception ex) { error = CMSError.GetDeleteError(ex); }
			if (error != null) return error.Msg;
			return string.Empty;
		}

		public static string SystemInsert(T entity)
		{
			CMSError error = null;
			try { dbset.Add(entity); DataContext.SaveChanges(); }
			catch (Exception ex) { error = CMSError.GetInsertError(ex); }
			if (error != null) return error.Msg;
			return string.Empty;
		}

		public static string SystemUpdate(T entity)
		{
			CMSError error = null;
			try { DataContext.Entry(entity).CurrentValues.SetValues(entity); DataContext.SaveChanges(); }
			catch (Exception ex) { error = CMSError.GetInsertError(ex); }
			if (error != null) return error.Msg;
			return string.Empty;
		}
	}
}