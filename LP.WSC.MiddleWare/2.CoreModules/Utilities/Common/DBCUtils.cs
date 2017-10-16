using System;
using System.Diagnostics;
using LP.Core.Utilities.Exceptions;

namespace LP.Core.Utilities.Common
{
    public enum DBCConditionType
    {
        Unknown,
        Ensure,
        Require,
        Invariant
    }

    /// <summary>
    /// Design By Contract
    /// </summary>
    /// <example>
    /// <code>
    /// public string RetrieveUserNameById(string id)
    /// {
    ///	    //
    ///	    // Check precondition
    ///	    //
    ///     DBCUtils.Ensure(id != null, "Null ids are not allowed");
    ///     
    ///     ///
    ///     /// get name from database
    ///     ///
    ///     
    ///	    //
    ///	    // Check postcondition
    ///	    //
    ///     DBCUtils.Require(name != null, "Name should not be null");
    /// }
    /// </code>
    /// </example>
    public sealed class DBCUtils
    {
        private DBCUtils()
        {
        }

        public static string FormatStackInfo(string message)
        {
            return FormatStackInfo(1, message);
        }

        public static string FormatStackInfo()
        {
            return FormatStackInfo(1);
        }

        public static string FormatStackInfo(int framesToSkip, string message)
        {
            return FormatStackInfo(framesToSkip + 1) + " : " + message;
        }

        public static string FormatStackInfo(int framesToSkip)
        {
            try
            {
                StackTrace stackTrace = new StackTrace(framesToSkip + 1, true);
                StackFrame stackFrame = stackTrace.GetFrame(0);
                string fileName = stackFrame.GetFileName();
                int lineNumber = stackFrame.GetFileLineNumber() - 1;
                int colNumber = stackFrame.GetFileColumnNumber();
                return fileName + "(" + lineNumber + "," + colNumber + ")";
            }
            catch (Exception ex)
            {
                return "Error generating stack info. Reason : " + ex.Message;
            }
        }


        private static void Assert(bool assertion, DBCConditionType type, string message, int framesToSkip)
        {
            switch (type)
            {
                case DBCConditionType.Ensure:
                    {
                        string msg = FormatStackInfo(framesToSkip + 1, "Pre Condition Failed : " + message);
                        Debug.WriteLine(msg);
                        throw new DBCViolationException(msg, type);
                    }

                case DBCConditionType.Require:
                    {
                        string msg = FormatStackInfo(framesToSkip + 1, "Post Condition Failed : " + message);
                        Debug.WriteLine(msg);
                        throw new DBCViolationException(msg, type);
                    }

                case DBCConditionType.Invariant:
                    {
                        string msg = FormatStackInfo(framesToSkip + 1, "Invariant Violation : " + message);
                        Debug.WriteLine(msg);
                        throw new DBCViolationException(msg, type);
                    }
            }
        }

        /// <summary>
        /// Ensures a Precondition is met
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Ensure(bool assertion)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Ensure, "", 1);
            }
        }

        /// <summary>
        /// Ensures a Precondition is met
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Ensure(bool assertion, string message)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Ensure, message, 1);
            }
        }

        /// <summary>
        /// Requires a Postcondition being met
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Require(bool assertion)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Require, "", 1);
            }
        }

        /// <summary>
        /// Requires a Postcondition being met
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Require(bool assertion, string message)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Require, message, 1);
            }
        }

        /// <summary>
        /// Checks a invariant violation.
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Invariant(bool assertion)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Invariant, "", 1);
            }
        }

        /// <summary>
        /// Checks a invariant violation.
        /// </summary>
        /// <remarks>This method is only available in DEBUG mode.</remarks>
        [Conditional("DEBUG")]
        public static void Invariant(bool assertion, string message)
        {
            if (!assertion)
            {
                Assert(assertion, DBCConditionType.Invariant, message, 1);
            }
        }
    }
}