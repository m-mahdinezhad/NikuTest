using Identity.Application.Common;
using Identity.Application.DTOs;
using Identity.Application.Interfaces;
using Identity.Domain.Models;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<UserResponseDto>> CreateAsync(CreateUserDto dto)
    {
        _logger.LogInformation("Creating user with mobile: {Mobile}", dto.Mobile);

        if (await _userRepository.ExistsByMobileAsync(dto.Mobile))
        {
            _logger.LogWarning("User with mobile {Mobile} already exists", dto.Mobile);
            return ApiResponse<UserResponseDto>.Fail("کاربری با این شماره موبایل قبلاً ثبت شده است.");
        }

        var user = new User(Guid.NewGuid(), dto.FullName, dto.Mobile);
        await _userRepository.AddAsync(user);

        _logger.LogInformation("User created with Id: {Id}", user.Id);
        return ApiResponse<UserResponseDto>.Ok(UserResponseDto.FromDomain(user), "کاربر با موفقیت ایجاد شد.");
    }

    public async Task<ApiResponse<UserResponseDto>> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            return ApiResponse<UserResponseDto>.Fail("کاربر یافت نشد.");

        return ApiResponse<UserResponseDto>.Ok(UserResponseDto.FromDomain(user));
    }

    public async Task<PagedApiResponse<UserResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, string? search = null)
    {
        var totalCount = await _userRepository.GetCountAsync(search);
        var users = await _userRepository.GetAllAsync(page, pageSize, search);
        var userDtos = users.Select(UserResponseDto.FromDomain).ToList();

        return PagedApiResponse<UserResponseDto>.OkPaged(userDtos, totalCount, page, pageSize);
    }
}
