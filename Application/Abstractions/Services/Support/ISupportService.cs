using Application.Common.Results;
using Application.Dtos.Support;

namespace Application.Abstractions.Services.Support;

public interface ISupportService
{
    Task<Result> CreateSupportRequestAsync(CreateSupportDto dto);
}
