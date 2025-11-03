using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
namespace oxyzenapp.Models
{
    public static class Helpers
    {
        public static long RandomLong(long min = long.MinValue, long max = long.MaxValue)
        {
            if (min > max)
                throw new ArgumentException("min must be less than or equal to max");

            byte[] buffer = new byte[8];
            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            rng.GetBytes(buffer);

            long raw = BitConverter.ToInt64(buffer, 0);
            long range = max - min;

            // Normalize to positive range
            long result = Math.Abs(raw % range) + min;
            return result;
        }
    }
}