namespace CollectionRPG.Server.Data;

public interface IGachaRepository
{
    /// <summary>가챠 결과를 account_gacha에 저장. 실패 시 false 반환.</summary>
    Task<bool> SaveResultAsync(string accountId, IReadOnlyList<int> characterIds);

    /// <summary>가챠 로그를 account_gacha_log에 기록. fire-and-forget용.</summary>
    Task LogAsync(string accountId, IReadOnlyList<int> characterIds);
}
