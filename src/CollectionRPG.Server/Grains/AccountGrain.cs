using CollectionRPG.Server.Data;
using CollectionRPG.Server.GrainInterfaces;
using CollectionRPG.Shared.Packets;
using Microsoft.Extensions.Logging;
using Orleans;

namespace CollectionRPG.Server.Grains;

public class AccountGrain : Grain, IAccountGrain
{
    private readonly IAccountRepository _repository;
    private readonly IGachaRepository _gachaRepository;
    private readonly DataManager _dataManager;
    private readonly ILogger<AccountGrain> _logger;

    public AccountGrain(
        IAccountRepository repository,
        IGachaRepository gachaRepository,
        DataManager dataManager,
        ILogger<AccountGrain> logger)
    {
        _repository = repository;
        _gachaRepository = gachaRepository;
        _dataManager = dataManager;
        _logger = logger;
    }

    public async Task<LoginResponse> Login(LoginRequest request)
    {
        _logger.LogInformation("Login attempt for user: {UserId}", request.UserId);

        var exists = await _repository.SearchAsync(request.UserId);
        if (!exists)
        {
            return new LoginResponse
            {
                Success = false,
                IsNewUser = true,
                Message = "Account not found. Please create an account."
            };
        }

        return await _repository.LoginAsync(request.UserId, request.Password);
    }

    public async Task<CreateAccountResponse> CreateAccount(CreateAccountRequest request)
    {
        _logger.LogInformation("CreateAccount for user: {UserId}", request.UserId);

        return await _repository.CreateAsync(
            request.UserId, request.Password,
            request.MidnightTermAgreed);
    }

    public async Task<GachaSingleResponse> PullGachaSingle(GachaSingleRequest request)
    {
        _logger.LogInformation("Gacha single pull for user: {UserId}", request.UserId);

        var uniqueId = RollOne();
        var ids = new[] { uniqueId };

        var saved = await _gachaRepository.SaveResultAsync(request.UserId, ids);
        if (!saved)
        {
            return new GachaSingleResponse { Success = false, Message = "Failed to save gacha result." };
        }

        _ = _gachaRepository.LogAsync(request.UserId, ids)
            .ContinueWith(t => _logger.LogError(t.Exception, "Failed to log gacha for {UserId}", request.UserId),
                TaskContinuationOptions.OnlyOnFaulted);

        return new GachaSingleResponse
        {
            Success = true,
            Message = "Gacha pull complete!",
            UniqueId = uniqueId
        };
    }

    public async Task<GachaMultiResponse> PullGachaMulti(GachaMultiRequest request)
    {
        _logger.LogInformation("Gacha multi pull for user: {UserId}", request.UserId);

        var uniqueIds = new List<int>(10);
        for (int i = 0; i < 10; i++)
            uniqueIds.Add(RollOne());

        var saved = await _gachaRepository.SaveResultAsync(request.UserId, uniqueIds);
        if (!saved)
        {
            return new GachaMultiResponse { Success = false, Message = "Failed to save gacha result." };
        }

        _ = _gachaRepository.LogAsync(request.UserId, uniqueIds)
            .ContinueWith(t => _logger.LogError(t.Exception, "Failed to log gacha for {UserId}", request.UserId),
                TaskContinuationOptions.OnlyOnFaulted);

        return new GachaMultiResponse
        {
            Success = true,
            Message = "Gacha 10-pull complete!",
            UniqueIds = uniqueIds
        };
    }

    private int RollOne()
    {
        var roll = Random.Shared.Next(1, 10001);
        int cumulative = 0;
        foreach (var item in _dataManager.GachaItems)
        {
            cumulative += item.AppearanceRate;
            if (roll <= cumulative)
                return item.UniqueId;
        }
        return _dataManager.GachaItems[^1].UniqueId;
    }
}
