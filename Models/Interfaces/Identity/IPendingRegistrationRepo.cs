namespace CommerceShop.Models.Interfaces.Identity
{
    public interface IPendingRegistrationRepo
    {
        Task AddAsync(PendingRegistration pendingRegistration, 
            CancellationToken cancellationToken = default);
        Task<PendingRegistration?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<PendingRegistration?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        void Remove(PendingRegistration pendingRegistration);
    }
}
