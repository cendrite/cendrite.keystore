using Keystore.Domain.Aggregates;
using Keystore.Application.Abstractions;

namespace Keystore.Application.Contracts;

public interface IKeyBundleRepository : IRepository<KeyBundle>
{
    Task<IReadOnlyList<KeyBundle>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
}
