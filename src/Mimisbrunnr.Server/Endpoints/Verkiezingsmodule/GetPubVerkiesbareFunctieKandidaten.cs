using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetPubVerkiesbareFunctieKandidaten(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<QueryRequest.SkipTake, Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/rondes/{rondeId:int}/functies/{functieId:int}/kandidaten/pub");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> ExecuteAsync(QueryRequest.SkipTake req, CancellationToken ct)
    {
        var rondeId = Route<int>("rondeId");
        var functieId = Route<int>("functieId");
        return verkiezingsmoduleService.GetPubVerkiesbareFunctieKandidaten(rondeId,functieId, ct);
    }
}