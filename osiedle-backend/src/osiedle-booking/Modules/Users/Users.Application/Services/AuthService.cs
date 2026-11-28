using Microsoft.Extensions.Logging;
using Notifications.Application.Interfaces;
using osiedle_booking.BuildingBlocks;
using osiedle_booking.BuildingBlocks.Roles;
using osiedle_booking.BuildingBlocks.ValueObjects;
using Users.Application.Abstractions;
using Users.Application.Abstractions.Repositories.Users;
using Users.Application.Abstractions.Services.Identity;
using Users.Application.Abstractions.Services.Tokens;
using Users.Application.Errors;
using Users.Application.DTOs;
using Users.Domain.Entity.User;
using Users.Domain.Entity.User.ValueObjects;
using Users.Domain.Errors;

namespace Users.Application.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityCredentialsService _identityCredentialsService;
    private readonly IIdentityAccountService _identityAccountService;
    private readonly IIdentityEmailService _identityEmailService;
    private readonly ILogger<AuthService> _logger;
    private readonly IRoleService _roleManager;
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationInternalApi _notificationInternalApi;

    public AuthService( IIdentityCredentialsService identityCredentialsService,
        IIdentityAccountService identityAccountService, IIdentityEmailService identityEmailService,
        ILogger<AuthService> logger, IRoleService roleManager, ITokenService tokenService,
        IUnitOfWork unitOfWork, IUserRepository userRepository,
        INotificationInternalApi notificationInternalApi)
    {
        _identityCredentialsService = identityCredentialsService; 
        _identityAccountService = identityAccountService;
        _identityEmailService = identityEmailService;
        _logger = logger;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _notificationInternalApi = notificationInternalApi;
    }
    
     /*private async Task<Result<Guid>> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        var identityResult = await _identityAccountService.CreateIdentityAsync(
            request.Email,  request.Email, request.Password, ct);

        if (identityResult.IsFailure)
            return Result<Guid>.Failure(identityResult.Error);
        
        var user = User.Create(UserId.From(identityResult.Value.UserId),
            Name.Create(request.FirstName, request.LastName),  request.Email);

        _userRepository.Add(user);
        
        var code = await _identityEmailService.GenerateEmailConfirmationTokenAsync(user.Id, ct);

        if (code.IsFailure)
            return Result<Guid>.Failure(code.Error);
        
        await _notificationInternalApi.SendVerificationLinkAsync(request.Email, code.Value, ct);

        _logger.LogInformation($"User confirm code: {code.Value}"); // TODO: delete this logging

        await _unitOfWork.SaveChangesAsync(ct);
        
        return Result<Guid>.Success(user.Id);
    }

    public async Task<Result> RegisterBusinessAccountAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        var registedAccount = await RegisterAsync(request, ct);

        var registedAccountValue = registedAccount.Value;
        var roleResponse = await _roleManager.AddToRoleAsync(UserId.From(registedAccountValue),UserRoles.User, ct);
        if(roleResponse.IsFailure)
            return Result<string>.Failure(roleResponse.Error);
    }*/


     #region Registration
     public Task<Result<Guid>> RegisterBusinessAccountAsync(
         RegisterUserRequest request,
         CancellationToken ct = default)
         => RegisterWithRoleAsync(request, UserRoles.BusinessOwner, ct);

     public Task<Result<Guid>> RegisterClientAccountAsync(
         RegisterUserRequest request,
         CancellationToken ct = default)
         => RegisterWithRoleAsync(request, UserRoles.User, ct);

     private async Task<Result<Guid>> RegisterWithRoleAsync(
         RegisterUserRequest request,
         string role,
         CancellationToken ct)
     {
         var identityResult = await _identityAccountService.CreateIdentityAsync(
             request.Email, request.Email, request.Password, ct);

         if (identityResult.IsFailure)
             return Result<Guid>.Failure(identityResult.Error);

         var userId = UserId.From(identityResult.Value.UserId);
         
         var roleResponse = await _roleManager.AddToRoleAsync(userId, role, ct);
         if (roleResponse.IsFailure)
             return Result<Guid>.Failure(roleResponse.Error);
         
         var user = User.Create(
             userId,
             Name.Create(request.FirstName, request.LastName),
             request.Email);

         _userRepository.Add(user);
         await _unitOfWork.SaveChangesAsync(ct);
         
         var codeResult = await _identityEmailService.GenerateEmailConfirmationTokenAsync(userId, ct);
         if (codeResult.IsFailure)
             return Result<Guid>.Failure(codeResult.Error);

         await _notificationInternalApi.SendVerificationLinkAsync(request.Email, codeResult.Value, ct);

         return Result<Guid>.Success(userId.Value);
     }
     #endregion
    public async Task<Result> ConfirmClientAccount(
        SendBookingOtpRequest request,
        CancellationToken ct = default)
    {
        var otpResult = await _identityAccountService.GetOrCreateAndGenerateOtpAsync(request.Email, ct);
        if (otpResult.IsFailure)
            return Result.Failure(otpResult.Error);
        
        if (otpResult.Value.IsNewUser)
        {
            var user = User.Create(
                otpResult.Value.UserId,
                Name.Create(request.FirstName.Trim(), request.LastName.Trim()),
                request.Email.Trim());

            _userRepository.Add(user);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        
        await _notificationInternalApi.SendVerificationLinkAsync(request.Email, otpResult.Value.Code, ct);

        _logger.LogInformation("Booking OTP code for {Email}: {Code}", request.Email, otpResult.Value.Code); // TODO: delete this logging

        return Result.Success();
    }
     
    public async Task<Result<TokenResponseDto>> ConfirmReservationByOtpCode(VerifyOtpRequest request, CancellationToken ct = default)
    {
        var isOtpValid = await _identityAccountService.VerifyEmailConfirmationTokenAsync(request.Email, request.Code, ct);
        if (isOtpValid.IsFailure)
            return Result<TokenResponseDto>.Failure(IdentityErrors.InvalidOtp);
        
        var user = await _identityAccountService.FindByEmailAsync(request.Email, ct);
        if (user.IsFailure)
            return Result<TokenResponseDto>.Failure(IdentityErrors.NotFound);

        var tokens = await _tokenService.GenerateTokensAsync(UserId.From(user.Value.Id),
            user.Value.Email, user.Value.Roles, ct);
        
        return Result<TokenResponseDto>.Success(tokens.Value);
    }
    
    public async Task<Result<TokenResponseDto>> AuthenticateAsync(AuthRequest request, CancellationToken ct = default)
    {
        var user = await _identityAccountService.FindByEmailAsync(request.Email, ct);

        if (user.IsFailure)
            return Result<TokenResponseDto>.Failure(IdentityErrors.InvalidCredentials); // одинаково с неверным паролем — без утечки enumeration
        

        var isPasswordCorrect = await _identityCredentialsService.CheckPasswordAsync(UserId.From(user.Value.Id),
            request.Password, ct);
        
        if (isPasswordCorrect.IsFailure)
            return Result<TokenResponseDto>.Failure(isPasswordCorrect.Error);
        
        
        var tokens = await _tokenService.GenerateTokensAsync(UserId.From(user.Value.Id),
            user.Value.Email, user.Value.Roles, ct);

        return Result<TokenResponseDto>.Success(tokens.Value);
    }
    
    public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _identityAccountService.FindByEmailAsync(request.Email, ct);
        if (user.IsFailure)
        {
            _logger.LogError(user.Error.Description);
            return Result.Success();
        }
        
        var token = await _identityCredentialsService.GeneratePasswordResetTokenAsync(UserId.From(user.Value.Id),ct);
        
        _logger.LogInformation("Password reset token for user {UserId}: {Token}", user.Value.Id, token.Value); // TODO: удалить логирование токена и перенести его отправку на почту когда появится сервис нотификации

        return Result.Success();
    }
    
    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto request, CancellationToken ct = default)
    {
        var user = await _identityAccountService.FindByEmailAsync(request.Email, ct);
        if (user.IsFailure)
            return Result<string>.Failure(UserErrors.EmailNotRegistered); // TODO: пройтись везде по тексту ответа
        
        var resetPassResult = await _identityCredentialsService.ResetPasswordAsync(UserId.From(user.Value.Id),
            request.Token, request.NewPassword!, ct);

        if (resetPassResult.IsFailure)
            return Result<string>.Failure(UserErrors.PasswordResetFailed);
        
        return Result<string>.Success("The password was successfully recovered.");
    }
    
    public async Task<Result<string>> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken ct = default)
    {
        var user = await _identityAccountService.FindByEmailAsync(request.Email, ct);
        if (user.IsFailure)
            return Result<string>.Failure(UserErrors.EmailNotRegistered);
        
        var result = await _identityEmailService.ConfirmEmailAsync(UserId.From(user.Value.Id), request.Token, ct);
        if (result.IsFailure)
            return Result<string>.Failure(UserErrors.EmailConfirmationFailed);

        return Result<string>.Success("Email confirmed successfully.");
    }
}