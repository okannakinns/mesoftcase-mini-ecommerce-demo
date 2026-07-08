using System.ComponentModel.DataAnnotations;
using MesoftCase.Application.Cart;

namespace MesoftCase.Web.Features.Cart.Requests;

public sealed class AddToCartRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public Guid VariantId { get; set; }

    [Required]
    [Range(CartLimits.MinQuantity, CartLimits.MaxQuantity)]
    public int Quantity { get; set; } = 1;
}
