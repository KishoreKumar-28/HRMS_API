using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.WordDocProcessor
{
    public class WordEditResult
    {
        public byte[] UpdatedDocx { get; set; } = Array.Empty<byte>();
        public byte[] UpdatedPdf { get; set; } = Array.Empty<byte>();
    }
}
