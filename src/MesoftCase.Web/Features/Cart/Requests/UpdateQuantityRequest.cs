using System.ComponentModel.DataAnnotations;
using MesoftCase.Application.Cart;

namespace MesoftCase.Web.Features.Cart.Requests;

public sealed class UpdateQuantityRequest
{
    [Required]
    [Range(CartLimits.MinQuantity, CartLimits.MaxQuantity)]
    public int Quantity { get; set; }
}
