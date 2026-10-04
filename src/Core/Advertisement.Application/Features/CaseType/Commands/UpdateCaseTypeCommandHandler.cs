using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.CaseType.Dtos;
using Advertisement.Application.Models.Common;
using Advertisement.Domain.Entities;
using AutoMapper;
using Mediator;

namespace Advertisement.Application.Features.CaseType.Commands;

public class UpdateCaseTypeCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCaseTypeCommand, OperationResult<bool>>
{
    public async ValueTask<OperationResult<bool>> Handle(UpdateCaseTypeCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.CaseTypeRepository.GetByIdAsync(request.Dto.Id);
        if (entity == null)
            return OperationResult<bool>.FailureResult("CaseType not found");
     
        entity.Name = request.Dto.Name; 
        await unitOfWork.CaseTypeRepository.UpdateAsync(entity);
        return OperationResult<bool>.SuccessResult(true);
    }
}
