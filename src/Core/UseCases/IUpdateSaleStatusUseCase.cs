using UTMMartek_Lalo.Core.Entities;

namespace UTMMartek_Lalo.Core.UseCases;

/// <summary>
/// Use case for updating exclusively the status of an existing sale.
/// Demonstrates the principle of Interface Segregation by providing a specialized action.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the use case to modify the status of a specific sale.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="newStatus">The new status to apply.</param>
    /// <param name="cancellationToken">Propagates notification that operations should be canceled.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(int id, SaleStatus newStatus, CancellationToken cancellationToken = default);
}
