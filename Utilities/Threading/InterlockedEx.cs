using System;
using System.Threading;

namespace LP.Core.Utilities.Threading
{
    public static class InterlockedEx
    {
        public static Boolean IfThen(ref Int32 val, Int32 @if, Int32 @then)
        {
            return (Interlocked.CompareExchange(ref val, @then, @if) == @if);
        }

        public static Boolean IfThen(ref Int32 val, Int32 @if, Int32 @then, out Int32 prevVal)
        {
            prevVal = Interlocked.CompareExchange(ref val, @then, @if);
            return (prevVal == @if);
        }

        public static Int32 And(ref Int32 target, Int32 with)
        {
            Int32 i, j = target;
            do
            {
                i = j;
                j = Interlocked.CompareExchange(ref target, i & with, i);
            } while (i != j);
            return j;
        }


        public static Int32 Or(ref Int32 target, Int32 with)
        {
            Int32 i, j = target;
            do
            {
                i = j;
                j = Interlocked.CompareExchange(ref target, i | with, i);
            } while (i != j);
            return j;
        }

        public static Int32 Xor(ref Int32 target, Int32 with)
        {
            Int32 i, j = target;

            do
            {
                i = j;
                j = Interlocked.CompareExchange(ref target, i ^ with, i);
            } while (i != j);
            return j;
        }
    }
}
