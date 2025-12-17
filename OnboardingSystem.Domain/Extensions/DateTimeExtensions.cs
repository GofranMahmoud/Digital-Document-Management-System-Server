using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnboardingSystem.Domain.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime? ToServerLocal(this DateTime? utcDateTime)
        {
            if (!utcDateTime.HasValue) return null;

            var asUtc = DateTime.SpecifyKind(utcDateTime.Value, DateTimeKind.Utc);

            return asUtc.ToLocalTime();
        }

        public static DateTime ToServerLocal(this DateTime utcDateTime)
        {
            var asUtc = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
            return asUtc.ToLocalTime();
        }
    }
}
