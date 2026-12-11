using GtdAnalytics.Data.Import;
using System;
using System.Threading.Tasks;

namespace GtdAnalytics.Services.Interfaces
{
    public interface IImportService
    {
        Task<ImportResult> ImportFromCsvAsync(
            string filePath,
            int maxRows,
            bool clearBeforeImport,
            IProgress<int>? progress = null);
    }
}