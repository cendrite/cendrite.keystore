using Cendrite.Message.Contracts.Messages.Device;
using Keystore.Application.Abstractions;
using Keystore.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Keystore.Application.Features.KeyBundle.Consumers;

public sealed class DeviceDeletedConsumer(
        IKeyBundleRepository keyBundleRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeviceDeletedConsumer> logger)
        : IConsumer<DeviceDeletedMessage>
{
    public async Task Consume(ConsumeContext<DeviceDeletedMessage> context)
    {
        var ct = context.CancellationToken;

        try
        {
            var keyBundle = await keyBundleRepository.GetByIdAsync(context.Message.DeviceId, ct);
            if (keyBundle is null)
                return;

            await keyBundleRepository.DeleteAsync(keyBundle, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An exception occured while trying to process device deleted event");
            throw;
        }
    }
}
