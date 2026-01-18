using UserApi.Data;
using UserApi.DTOs;
using UserApi.Repositories;

namespace UserApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email
            };

            await _repo.AddAsync(user);
            return new UserDto(user.Id, user.Name, user.Email);
        }

        public async Task<UserDto?> GetAsync(Guid id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user == null ? null : new UserDto(user.Id, user.Name, user.Email);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateUserDto dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return false;

            user.Name = dto.Name;
            user.Email = dto.Email;
            await _repo.UpdateAsync(user);
            return true;
        }
    }
}
