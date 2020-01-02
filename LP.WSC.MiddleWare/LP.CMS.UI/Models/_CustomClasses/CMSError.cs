using System;

namespace LP.CMS.UI
{
    public class CMSError
    {
        public CMSError()
        {
        }

        public CMSError(string _Msg)
        {
            this.Msg = _Msg;
            this.Success = false;
        }

        public CMSError(string _Msg,string title)
        {
            this.Msg = _Msg;
            this.Title = title;
            this.Success = false;
        }

        public CMSError(bool success)
        {
            this.Success = success;
        }

        public CMSError(Exception ex)
        {
            this.Msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            this.Success = false;
        }

        public string Title { get; set; }
        public string Msg { get; set; }

        public bool Success { get; set; }
        public object Data { get; set; }

        public static CMSError SaveResponse(string entityName, CMSError error)
        {
            if (error != null)
            {
                error.Success = false;
                error.Title = Resources.CommonWords.Error;
                return error;
            }
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(entityName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = entityName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.SavedMessage, localizedName),
                Title = Resources.CommonWords.SavedSuccessfully,
                Success = true
            };
        }

        public static CMSError DeleteResponse(string entityName, CMSError error)
        {
            if (error != null)
            {
                error.Success = false;
                error.Title = Resources.CommonWords.Error;
                return error;
            }
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(entityName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = entityName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.DeleteMessage, localizedName),
                Title = Resources.CommonWords.Delete,
                Success = true
            };
        }

        public static CMSError UniqueConstraint(string entityName = "")
        {
            if (string.IsNullOrEmpty(entityName)) return new CMSError { Msg = Resources.CommonWords.UniqueConstraint, Title = Resources.CommonWords.Error };
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.EntityUniqueConstraint, entityName),
                Title = Resources.CommonWords.Error
            };
        }

        public static CMSError AlreadyDeleted(string entityName = "")
        {
            if (string.IsNullOrEmpty(entityName)) return new CMSError
            {
                Msg = Resources.CommonWords.DeletedByAnother,
                Title = Resources.CommonWords.Error,
                Success = false
            };
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(entityName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = entityName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.EntityDeletedByAnother, localizedName),
                Title = Resources.CommonWords.Error,
                Success = false
            };
        }

        public static string AlreadyDeletedMsg(string entityName = "")
        {
            if (string.IsNullOrEmpty(entityName)) return Resources.CommonWords.DeletedByAnother;
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(entityName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = entityName;
            return string.Format(Resources.CommonWords.EntityDeletedByAnother, localizedName);
        }

        public static CMSError ChangedByAnotherError(string entityName = "")
        {
            if (string.IsNullOrEmpty(entityName)) return new CMSError { Msg = Resources.CommonWords.ChangedByAnother, Title = "ConcurrencyError" };
            string localizedName = entityName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.EntityChangedByAnother, localizedName),
                Title = "ConcurrencyError"
            };
        }

        public static CMSError GetInsertError(System.Exception ex)
        {
            CMSError currentError = new CMSError();
            if (ex.InnerException != null)
            {
                if (ex.InnerException.InnerException != null)
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.InnerException.Message;
                }
                else
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.Message;
                }
            }
            else
            {
                currentError.Title = Resources.CommonWords.Error;
                currentError.Msg = ex.Message;
            }
            return currentError;
        }

        public static CMSError GetUpdateError(System.Exception ex)
        {
            CMSError currentError = new CMSError();
            if (ex.InnerException != null)
            {
                if (ex.InnerException.InnerException != null)
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.InnerException.Message;
                }
                else
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.Message;
                }
            }
            else
            {
                currentError.Title = Resources.CommonWords.Error;
                currentError.Msg = ex.Message;
            }
            return currentError;
        }

        public static CMSError GetDeleteError(System.Exception ex)
        {
            CMSError currentError = new CMSError();
            if (ex.HResult == -2146233087 && ex.Source == "EntityFramework" && ex.GetType().ToString() == "System.Data.Entity.Infrastructure.DbUpdateException")
            {
                string entityName = "";
                if (ex.InnerException != null && ex.InnerException.InnerException != null)
                {
                    string innerMsg = ex.InnerException.InnerException.Message;
                    innerMsg = innerMsg.Replace("The DELETE statement conflicted with the REFERENCE constraint \"FK_", "");
                    entityName = innerMsg.Split('_')[0];
                }
                else { entityName = "Other tables"; }
                currentError = HasRelatedDataError(entityName);
                return currentError;
            }
            if (ex.InnerException != null)
            {
                if (ex.InnerException.InnerException != null)
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.InnerException.Message;
                }
                else
                {
                    currentError.Title = Resources.CommonWords.Error;
                    currentError.Msg = ex.InnerException.Message;
                }
            }
            else
            {
                currentError.Title = Resources.CommonWords.Error;
                currentError.Msg = ex.Message;
            }
            return currentError;
        }

        public static CMSError HasRelatedDataError(string entityName)
        {
            if (string.IsNullOrEmpty(entityName)) return new CMSError { Msg = Resources.CommonWords.HasRelatedData, Title = Resources.CommonWords.Deleted };
            string localizedName = entityName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.HasRelatedData, localizedName),
                Title = Resources.CommonWords.Error
            };
        }

        public static CMSError CodeExistsError()
        {
            return new CMSError
            {
                Msg = Resources.CommonWords.CodeExists,
                Title = Resources.CommonWords.Error
            };
        }

        public static CMSError FieldExistsError(string FieldName)
        {
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(FieldName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = FieldName;
            return new CMSError
            {
                Msg = string.Format(Resources.CommonWords.FieldExists, localizedName),
                Title = Resources.CommonWords.Error
            };
        }
        public static string FieldExistsErrorMsg(string FieldName)
        {
            string localizedName = Resources.FieldsDictionary.ResourceManager.GetString(FieldName);
            if (string.IsNullOrEmpty(localizedName)) localizedName = FieldName;
            return string.Format(Resources.CommonWords.FieldExists, localizedName);
        }

        public static CMSError LoginIDExistsError()
        {
            return new CMSError
            {
                Msg = Resources.CommonWords.LoginIDExists,
                Title = Resources.CommonWords.Error
            };
        }
    }
}