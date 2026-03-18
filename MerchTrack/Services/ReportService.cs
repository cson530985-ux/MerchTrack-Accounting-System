using System;

namespace MerchTrack.Services
{
    public class ReportService : IReportService
    {
        public byte[] GenerateReport()
        {
            // Minimal implementation: return an empty byte array.
            return Array.Empty<byte>();
        }
    }
}
