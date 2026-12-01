using System;
using System.Collections.Generic;
using System.Text;

namespace project.BusinessLayer.Dtos
{
    public sealed class RegisterDto
    {
        public string name { get; set; }
        public string lastName { get; set; }
        public string mobile { get; set; }
        public string nationalCode { get; set; }
        public string LastDocument { get; set; }
    }
}
