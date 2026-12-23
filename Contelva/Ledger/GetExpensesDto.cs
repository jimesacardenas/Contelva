using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Contelva.Ledger;

/// <summary>The expenses dated in a year, or in one of its quarters.</summary>
public class GetExpensesDto : PagedResultRequestDto
{
    [Required]
    public int? Year { get; set; }

    [Range(1, 4)]
    public int? Quarter { get; set; }
}
