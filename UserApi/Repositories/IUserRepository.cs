using UserApi.Data;

namespace UserApi.Repositories
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetByIdAsync(Guid id);
        Task AddAsync(UserEntity user);
        Task UpdateAsync(UserEntity user);
    }
}
