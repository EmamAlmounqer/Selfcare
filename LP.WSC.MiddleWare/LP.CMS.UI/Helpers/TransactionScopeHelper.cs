using System;

namespace LP.CMS.UI
{
    public static class TransactionScopeHelper
    {
        // 1 Hour
        public static TimeSpan ScopeTimeOut { get { return new TimeSpan(1, 0, 0); } }
    }
}