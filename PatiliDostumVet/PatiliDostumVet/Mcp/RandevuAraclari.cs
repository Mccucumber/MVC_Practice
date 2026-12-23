using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol.Server;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Mcp;

[McpServerToolType]
public class RandevuAraclari
{
    private readonly RaporServisi _raporServisi;

    public RandevuAraclari(RaporServisi raporServisi)
    {
        _raporServisi = raporServisi;
    }

    [McpServerTool(Name = "randevularim"), Description("Kullanıcının hayvanlarına ait randevuları listeler")]
    public async Task<List<RandevuBilgiDto>> Randevularim(ClaimsPrincipal kullanici)
    {
        return await _raporServisi.UyeninRandevulari(kullanici.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
