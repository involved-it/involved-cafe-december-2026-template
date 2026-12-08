using MyToDoList.Application.Abstractions;
using MyToDoList.Application.Abstractions.Commands.GenerateToDoDescription;
using MyToDoList.Application.Business.Decorators;

namespace MyToDoList.Application.Business.CommandHandlers.GenerateToDoDescription;

[NonTransactional]
public class GenerateToDoDescriptionCommandHandler : ICommandHandler<GenerateToDoDescriptionCommand, string>
{
    public Task<string> HandleAsync(GenerateToDoDescriptionCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("Generating a description is not implemented yet: see GenerateToDoDescriptionCommandHandler.");
    }
}
