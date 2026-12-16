using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetOwnedVotes(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<QueryRequest.SkipTake, Result<VerkiezingsmoduleResponse.GetOwnedVotes>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/{id:int}/ownedvotes");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetOwnedVotes>> ExecuteAsync(QueryRequest.SkipTake req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetOwnedVotes(id, ct);
    }
}