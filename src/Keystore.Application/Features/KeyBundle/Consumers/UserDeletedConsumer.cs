using Cendrite.Message.Contracts.Messages.User;
using Keystore.Application.Abstractions;
using Keystore.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Keystore.Application.Features.KeyBundle.Consumers;

public sealed class UserDeletedConsumer(
        IKeyBundleRepository keyBundleRepository,
        IUnitOfWork unitOfWork,
        ILogger<UserDeletedConsumer> logger)
        : IConsumer<UserDeletedMessage>
{
    public async Task Consume(ConsumeContext<UserDeletedMessage> context)
    {
        var ct = context.CancellationToken;

        try
        {
            var keyBundles = await keyBundleRepository.GetByUserIdAsync(context.Message.UserId, ct);

            foreach (var keyBundle in keyBundles)
                await keyBundleRepository.DeleteAsync(keyBundle, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An exception occured while trying to process user deleted event");
            throw;
        }
    }
}
