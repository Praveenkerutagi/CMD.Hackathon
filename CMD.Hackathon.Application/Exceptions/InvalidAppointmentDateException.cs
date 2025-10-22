using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Hackathon.Application.Exceptions
{
    public class InvalidAppointmentDateException : Exception
    {
        public InvalidAppointmentDateException(string message) : base(message) { }
    }
}
