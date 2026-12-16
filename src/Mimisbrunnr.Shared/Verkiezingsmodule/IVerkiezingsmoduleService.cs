using Mimisbrunnr.Shared.Verkiezingsmodule.Dtos;
using Mimisbrunnr.Shared.Common;

namespace Mimisbrunnr.Shared.Verkiezingsmodule;

public interface IVerkiezingsmoduleService
{
    Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> GetPubVerkiezingen(QueryRequest.SkipTake req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetVerkiezingen>> GetVerkiezingen(CancellationToken ct);
    
    Task<Result<VerkiezingDto.Detailed>> GetVerkiezing(int id, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostVerkiezing>> PostVerkiezing(VerkiezingsmoduleRequest.PostVerkiezing req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PutVerkiezing>> PutVerkiezing(int id, VerkiezingsmoduleRequest.PutVerkiezing req, CancellationToken ct);

    Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezing>> DeleteVerkiezing(int id, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetVerkiezingVoters>> GetVerkiezingVoters(int verkiezingId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostVerkiezingVoter>> PostVerkiezingVoter(int verkiezingId, VerkiezingsmoduleRequest.PostVerkiezingVoter req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingVoter>> DeleteVerkiezingVoter(int verkiezingId, int voterId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> GetPubVerkiezingRondes(int verkiezingId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> GetVerkiezingRondes(int verkiezingId, CancellationToken ct);
    
    Task<Result<RondeDto.Detailed>> GetVerkiezingRonde(int rondeId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostVerkiezingRonde>> PostVerkiezingRonde(int verkiezingId, VerkiezingsmoduleRequest.PostVerkiezingRonde req, CancellationToken ct);
   
    Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingRonde>> DeleteVerkiezingRonde(int verkiezingId, int rondeId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PutRonde>> PutRonde(int id, VerkiezingsmoduleRequest.PutRonde req, CancellationToken ct);

    Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> GetPubRondeVerkiesbareFuncties(int rondeId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetRondeVerkiesbareFuncties>> GetRondeVerkiesbareFuncties(int rondeId, CancellationToken ct);
    
    Task<Result<VerkiesbareFunctieDto.Detailed>> GetRondeVerkiesbareFunctie(int verkiesbareFunctieId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostRondeVerkiesbareFunctie>> PostRondeVerkiesbareFunctie(int rondId, VerkiezingsmoduleRequest.PostRondeVerkiesbareFunctie req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.DeleteRondeVerkiesbareFunctie>> DeleteRondeVerkiesbareFunctie(int rondeId, int verkiesbareFunctieId, CancellationToken ct );
    
    Task<Result<VerkiezingsmoduleResponse.PutVerkiesbareFunctie>> PutVerkiesbareFunctie(int id, VerkiezingsmoduleRequest.PutVerkiesbareFunctie req, CancellationToken ct);

    Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> GetPubVerkiesbareFunctieKandidaten(int rondeId, int verkiesbareFunctieId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetVerkiesbareFunctieKandidaten>> GetVerkiesbareFunctieKandidaten(int verkiesbareFunctieId, CancellationToken ct);
    
    Task<Result<KandidaatDto.Detailed>> GetVerkiesbareFunctieKandidaat(int kandidaatId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostVerkiesbareFunctieKandidaat>> PostVerkiesbareFunctieKandidaat(int verkiesbareFunctieId, VerkiezingsmoduleRequest.PostVerkiesbareFunctieKandidaat req, CancellationToken ct);
        
    Task<Result<VerkiezingsmoduleResponse.DeleteVerkiesbareFunctieKandidaat>> DeleteVerkiesbareFunctieKandidaat(int verkiesbareFunctieId, int kandidaatId, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PutKandidaat>> PutKandidaat(int id, VerkiezingsmoduleRequest.PutKandidaat req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.PostKandidaatStem>> PostKandidaatStem(int verkiezingId, int verkiesbareFunctieId, VerkiezingsmoduleRequest.PostKandidaatStem req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetOwnedVotes>> GetOwnedVotes(int verkiezingId, CancellationToken ct);

    Task<Result<VerkiezingsmoduleResponse.PostVolmacht>> PostVolmacht(int verkiezingVoter, VerkiezingsmoduleRequest.PostVolmacht req, CancellationToken ct);
    
    Task<Result<VerkiezingsmoduleResponse.GetGestemd>> GetGestemd(int verkiesbareFunctieId, CancellationToken ct);

}