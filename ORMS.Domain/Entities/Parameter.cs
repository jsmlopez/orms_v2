using System;
using System.Collections.Generic;
using System.Text;

namespace ORMS.Domain.Entities
{
    public class Parameter
    {
        public string ParameterName { get; set; }
        public string ParameterCode { get; set; }
        public string AddText { get; set; }

        public bool ImageCheck { get; set; }
        public double ImageLeft { get; set; }
        public double ImageTop { get; set; }
        public double ImageWidth { get; set; }
        public double ImageHeight { get; set; }
        public string ImageDir { get; set; }

        public bool TextCheck { get; set; }
        public double TextLeft { get; set; }
        public double TextTop { get; set; }
        public string TextSign { get; set; }
        public string TextSeparator { get; set; }

        public string Time { get; set; }
        public string Date { get; set; }
        public string Font { get; set; }
        public string PtName { get; set; }
        public int? ParameterID { get; set; } // FK to ParameterFormat.ParameterID
    }
}