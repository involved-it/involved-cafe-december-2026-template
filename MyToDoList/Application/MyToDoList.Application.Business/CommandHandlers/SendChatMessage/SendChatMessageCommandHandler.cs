using MyToDoList.Application.Abstractions;
using MyToDoList.Application.Abstractions.Commands.SendChatMessage;
using MyToDoList.Application.Business.Decorators;

namespace MyToDoList.Application.Business.CommandHandlers.SendChatMessage;

[NonTransactional]
public class SendChatMessageCommandHandler : ICommandHandler<SendChatMessageCommand, string>
{
    private readonly IUserContext _userContext;

    public SendChatMessageCommandHandler(IUserContext userContext)
    {
        _userContext = userContext;
    }

    public Task<string> HandleAsync(SendChatMessageCommand command, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("The chatbot is not implemented yet: see SendChatMessageCommandHandler.");
    }
}
