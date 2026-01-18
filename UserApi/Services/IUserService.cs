using UserApi.DTOs;

namespace UserApi.Services
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(CreateUserDto dto);
        Task<UserDto?> GetAsync(Guid id);
        Task<bool> UpdateAsync(Guid id, UpdateUserDto dto);
    }
}
