namespace MerchTrack.Services
{
    public interface IReportService
    {
        /// <summary>
        /// Generates a report and returns it as a byte array.
        /// </summary>
        byte[] GenerateReport();
    }
}
