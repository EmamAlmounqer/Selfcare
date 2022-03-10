using System;

namespace LP.Core.Utilities.Comparers
{
    public struct SortProperty
    {
        #region Properties

        private bool descending;
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                if (value == null || value.Trim().Length == 0)
                    throw new ArgumentException("A property cannot have an empty name.");

                name = value.Trim();
            }
        }

        public bool Descending
        {
            get { return descending; }
            set { descending = value; }
        }

        #endregion

        #region Constructors

        public SortProperty(string propertyName)
        {
            if (propertyName == null || propertyName.Trim().Length == 0)
                throw new ArgumentException("A property cannot have an empty name.");

            name = propertyName.Trim();
            descending = false;
        }

        public SortProperty(string propertyName, bool sortDescending)
        {
            if (propertyName == null || propertyName.Trim().Length == 0)
                throw new ArgumentException("A property cannot have an empty name.");

            name = propertyName.Trim();
            descending = sortDescending;
        }

        #endregion
    }
}