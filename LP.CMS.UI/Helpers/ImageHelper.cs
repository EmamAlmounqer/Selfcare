using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace LP.CMS.UI
{
    public static class ImageHelper
    {
        public static string GetPath(string distinationKey)
        {
            return System.Web.HttpContext.Current.Server.MapPath(System.Web.Configuration.WebConfigurationManager.AppSettings[distinationKey].ToString());
        }

        public static string DeleteSysImage(object oldPhoto)
        {
            if (oldPhoto == null) return "done";
            string fileName = oldPhoto.ToString();
            if (string.IsNullOrEmpty(fileName)) return "done";
            try
            {
                string targetPath = System.Web.HttpContext.Current.Server.MapPath(SysImagesFolder);
                string targetFile = System.IO.Path.Combine(targetPath, fileName);
                System.IO.File.Delete(targetFile);
                string targetthumb = System.IO.Path.Combine(targetPath, "s-" + fileName);
                System.IO.File.Delete(targetthumb);
                return "done";
            }
            catch (Exception ex) { return ex.Message; }
        }

        public static string DeleteImage(string distinationKey, object oldPhoto)
        {
            if (oldPhoto == null) return "done";
            string fileName = oldPhoto.ToString();
            if (string.IsNullOrEmpty(fileName)) return "done";
            try
            {
                string targetPath = System.Web.HttpContext.Current.Server.MapPath(WebConfigurationManager.AppSettings[distinationKey].ToString());
                string targetFile = System.IO.Path.Combine(targetPath, fileName);
                System.IO.File.Delete(targetFile);
                string targetthumb = System.IO.Path.Combine(targetPath, "s-" + fileName);
                System.IO.File.Delete(targetthumb);
                return "done";
            }
            catch (Exception ex) { return ex.Message; }
        }

        public static CMSError SaveTempImageAs(HttpPostedFileBase file)
        {
            string extension = System.IO.Path.GetExtension(file.FileName).ToLower().Replace(".", "");
            if (!ImageHelper.AllowedImageTypes.Contains(extension)) new CMSError { Msg = "Extention (" + extension + ") is denied!" };
            try
            {
                string fullPath = System.Web.HttpContext.Current.Server.MapPath(TempImagesFolder);
                if (!System.IO.Directory.Exists(fullPath)) System.IO.Directory.CreateDirectory(fullPath);
                string fileName = Guid.NewGuid().ToString() + "." + extension;
                file.SaveAs(System.Web.HttpContext.Current.Server.MapPath(TempImagesFolder + fileName));
                return new CMSError { Title = "success", Msg = fileName };
            }
            catch (Exception ex) { return new CMSError { Msg = ex.Message }; }
        }

        public static List<string> AllowedImageTypes
        {
            get
            {
                string[] array = WebConfigurationManager.AppSettings["AllowedImageTypes"].ToString().Split(',');
                var lst = new List<string>(); lst.AddRange(array); return lst;
            }
        }

        public static string TempImagesFolder
        {
            get
            {
                return WebConfigurationManager.AppSettings["TempImages"].ToString();
            }
        }

        public static string SysImagesFolder
        {
            get
            {
                return WebConfigurationManager.AppSettings["SysImages"].ToString();
            }
        }

        public static string TempImagesURL
        {
            get
            {
                return System.Web.HttpContext.Current.Request.ApplicationPath + WebConfigurationManager.AppSettings["TempImages"].ToString().Replace("~/", "");
            }
        }

        public static string SysImagesURL
        {
            get
            {
                return System.Web.HttpContext.Current.Request.ApplicationPath + WebConfigurationManager.AppSettings["SysImages"].Replace("~/", "");
            }
        }

        public static void MoveToSysImagesFolder(object oldPhoto, object newPhoto)
        {
            if (newPhoto == null)//delete the oldPhoto here...........
            {
                if (oldPhoto != null) ImageHelper.DeleteSysImage(oldPhoto.ToString());
                return;
            }
            string fileName = newPhoto.ToString();
            if (string.IsNullOrEmpty(fileName)) return;
            try
            {
                string sourcePath = System.Web.HttpContext.Current.Server.MapPath(TempImagesFolder);
                if (!System.IO.Directory.Exists(sourcePath)) System.IO.Directory.CreateDirectory(sourcePath);
                string destenationPath = System.Web.HttpContext.Current.Server.MapPath(SysImagesFolder);
                if (!System.IO.Directory.Exists(destenationPath)) System.IO.Directory.CreateDirectory(destenationPath);
                string sourceFile = System.IO.Path.Combine(sourcePath, fileName);
                string destenationFile = System.IO.Path.Combine(destenationPath, fileName);
                System.IO.File.Move(sourceFile, destenationFile);
                DeleteSysImage(oldPhoto);
                return;
            }
            catch { return; }
        }

        public static void AddNewImage(string distinationKey, object newPhoto)
        {
            if (newPhoto == null) return;
            string fileName = newPhoto.ToString();
            if (string.IsNullOrEmpty(fileName)) return;
            try
            {
                string sourcePath = System.Web.HttpContext.Current.Server.MapPath(TempImagesFolder);
                if (!System.IO.Directory.Exists(sourcePath)) System.IO.Directory.CreateDirectory(sourcePath);
                string destenationPath = System.Web.HttpContext.Current.Server.MapPath(WebConfigurationManager.AppSettings[distinationKey].ToString());
                if (!System.IO.Directory.Exists(destenationPath)) System.IO.Directory.CreateDirectory(destenationPath);
                string sourceFile = System.IO.Path.Combine(sourcePath, fileName);
                string destenationFile = System.IO.Path.Combine(destenationPath, fileName);
                System.IO.File.Move(sourceFile, destenationFile);
                GenerateThumb(fileName, distinationKey);
                return;
            }
            catch { return; }
        }

        public static void UpdateImage(string distinationKey, object oldPhoto, object newPhoto)
        {
            if (newPhoto == null)//delete the oldPhoto here...........
            {
                if (oldPhoto != null) ImageHelper.DeleteImage(distinationKey, oldPhoto.ToString());
                return;
            }
            string fileName = newPhoto.ToString();
            if (string.IsNullOrEmpty(fileName)) return;
            try
            {
                string sourcePath = System.Web.HttpContext.Current.Server.MapPath(TempImagesFolder);
                if (!System.IO.Directory.Exists(sourcePath)) System.IO.Directory.CreateDirectory(sourcePath);
                string destenationPath = System.Web.HttpContext.Current.Server.MapPath(WebConfigurationManager.AppSettings[distinationKey].ToString());
                if (!System.IO.Directory.Exists(destenationPath)) System.IO.Directory.CreateDirectory(destenationPath);
                string sourceFile = System.IO.Path.Combine(sourcePath, fileName);
                string destenationFile = System.IO.Path.Combine(destenationPath, fileName);
                System.IO.File.Move(sourceFile, destenationFile);
                GenerateThumb(fileName, distinationKey);
                ImageHelper.DeleteImage(distinationKey, oldPhoto);
                return;
            }
            catch { return; }
        }

        public static void GenerateThumb(string fileName, string distinationKey)
        {
			return;
            string destenationPath = System.Web.HttpContext.Current.Server.MapPath(WebConfigurationManager.AppSettings[distinationKey].ToString());
            string destenationFile = System.IO.Path.Combine(destenationPath, fileName);
            System.Drawing.Bitmap imgOriginal = new System.Drawing.Bitmap(destenationFile);
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(185, 158);
            using (System.Drawing.Graphics graphics = System.Drawing.Graphics.FromImage(bmp))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                graphics.DrawImage(imgOriginal, 0, 0, 185, 158);
                bmp.Save(HttpContext.Current.Server.MapPath(WebConfigurationManager.AppSettings[distinationKey].ToString() + "s-" + fileName));
            }
        }
    }
}