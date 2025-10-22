using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public class FutureDateAttribute : ValidationAttribute
    {
        private readonly int _maxDaysInFuture;

        public FutureDateAttribute(int maxDaysInFuture = 60)
        {
            _maxDaysInFuture = maxDaysInFuture;
            ErrorMessage = $"Date must be in future and within {_maxDaysInFuture} days from today.";
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return false;
            if (value is not DateTime dt) return false;

            var now = DateTime.UtcNow;
            if (dt <= now) return false;
            if (dt > now.AddDays(_maxDaysInFuture)) return false;
            return true;
        }
    }
}
