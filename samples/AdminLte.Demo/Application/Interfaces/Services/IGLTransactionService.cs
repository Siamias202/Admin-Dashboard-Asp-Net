using AdminLte.Demo.Application.DTOs;
using AdminLte.Demo.Application.Common;

namespace AdminLte.Demo.Application.Interfaces.Services
{
    public interface IGLTransactionService
    {
        public Task<Result<UploadFileDto>> AddGLRecords();
    }
}
